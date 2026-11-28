import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResult
import com.bloomreach.sdk.maui.android.util.SerializeUtils.serializeData
import com.bloomreach.sdk.maui.android.util.getNullSafely
import com.bloomreach.sdk.maui.android.util.getRequired
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.Segment
import com.exponea.sdk.models.SegmentationDataCallback
import com.exponea.sdk.util.logOnException
import java.util.concurrent.ConcurrentHashMap

/**
 * One native callback per .NET SegmentationDataCallback registration, keyed by the ID issued on the .NET side,
 * so several registrations may observe the same category with their own includeFirstLoad behaviour.
 */
internal class MauiSegmentationDataCallback(
    val callbackId: String,
    override val exposingCategory: String,
    override val includeFirstLoad: Boolean,
    private val onData: (List<Segment>) -> Unit
) : SegmentationDataCallback() {
    override fun onNewData(segments: List<Segment>) {
        runCatching { onData(segments) }.logOnException()
    }
}

internal object MauiSegmentationRegistry {
    val callbacks = ConcurrentHashMap<String, MauiSegmentationDataCallback>()

    /** Native SDK drops all segmentation callbacks on stopIntegration; forget ours too. */
    fun releaseAll() = callbacks.clear()
}

private fun List<Segment>.toMauiList(): List<Map<String, String>> = map { HashMap(it) }

internal fun BloomreachSdkAndroid.getSegments(
    params: Map<String, Any?>,
    done: (MethodResult) -> Unit
) {
    if (!Exponea.isInitialized) {
        done(MethodResult.failure("SDK is not configured"))
        return
    }
    val category = params.getRequired<String>("exposingCategory")
    val force = params.getNullSafely("force", false) ?: false
    Exponea.getSegments(category, force) { segments ->
        runCatching {
            done(MethodResult.success(serializeData(segments.toMauiList())))
        }.logOnException()
    }
}

internal fun BloomreachSdkAndroid.registerSegmentationDataCallback(
    params: Map<String, Any?>,
    done: (MethodResult) -> Unit
) {
    val callbackId = params.getRequired<String>("callbackId")
    val callback = MauiSegmentationDataCallback(
        callbackId = callbackId,
        exposingCategory = params.getRequired("exposingCategory"),
        includeFirstLoad = params.getNullSafely("includeFirstLoad", false) ?: false
    ) { segments ->
        done(MethodResult.success(serializeData(segments.toMauiList())))
    }
    MauiSegmentationRegistry.callbacks.put(callbackId, callback)?.let {
        Exponea.unregisterSegmentationDataCallback(it)
    }
    Exponea.registerSegmentationDataCallback(callback)
}

internal fun BloomreachSdkAndroid.unregisterSegmentationDataCallback(callbackId: String?) {
    val id = callbackId ?: return
    MauiSegmentationRegistry.callbacks.remove(id)?.let {
        Exponea.unregisterSegmentationDataCallback(it)
    }
}
