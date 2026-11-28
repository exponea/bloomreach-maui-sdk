import android.content.Context
import android.view.View
import android.view.ViewGroup
import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResultForView
import com.bloomreach.sdk.maui.android.util.getNullSafely
import com.bloomreach.sdk.maui.android.util.getNullSafelyArray
import com.bloomreach.sdk.maui.android.util.getRequired
import com.bloomreach.sdk.maui.android.util.toMap
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.ContentBlockCarouselCallback
import com.exponea.sdk.models.ContentBlockSelector
import com.exponea.sdk.models.InAppContentBlock
import com.exponea.sdk.models.InAppContentBlockAction
import com.exponea.sdk.util.Logger
import com.exponea.sdk.util.logOnException
import java.util.UUID
import java.util.concurrent.ConcurrentHashMap
import kotlin.math.roundToInt

/**
 * Event sent to .NET for an in-app content block carousel; field usage depends on methodName.
 */
internal data class ContentBlockCarouselUpdateData(
    val methodName: String,
    val placeholderId: String? = null,
    val contentBlock: Map<String, Any>? = null,
    val contentBlocks: List<Map<String, Any>>? = null,
    val index: Int? = null,
    val count: Int? = null,
    val action: Map<String, Any>? = null,
    val errorMessage: String? = null,
    val height: Int? = null,
    val requestId: String? = null
)

/**
 * Answers to filter/sort requests sent to .NET. .NET answers synchronously from within the update call,
 * so the answer is available as soon as the update returns.
 */
internal object MauiCarouselSelectorResponses {
    private val responses = ConcurrentHashMap<String, List<String>>()

    fun put(requestId: String, ids: List<String>) {
        responses[requestId] = ids
    }

    fun take(requestId: String): List<String>? = responses.remove(requestId)
}

/** Lets .NET filter and sort the carousel content; falls back to the native behaviour if .NET doesn't answer. */
internal class MauiContentBlockSelector(
    private val customFilter: Boolean,
    private val customSort: Boolean,
    private val update: (ContentBlockCarouselUpdateData) -> Unit
) : ContentBlockSelector() {

    override fun filterContentBlocks(source: List<InAppContentBlock>): List<InAppContentBlock> {
        val defaultResult = super.filterContentBlocks(source)
        return if (customFilter) {
            request(
                "filterContentBlocks",
                defaultResult
            ) ?: defaultResult
        } else {
            defaultResult
        }
    }

    override fun sortContentBlocks(source: List<InAppContentBlock>): List<InAppContentBlock> {
        // .NET receives the default order and may reorder it
        val defaultResult = super.sortContentBlocks(source)
        return if (customSort) {
            request(
                "sortContentBlocks",
                defaultResult
            ) ?: defaultResult
        } else {
            defaultResult
        }
    }

    private fun request(
        methodName: String,
        source: List<InAppContentBlock>
    ): List<InAppContentBlock>? {
        val requestId = UUID.randomUUID().toString()
        runCatching {
            update(
                ContentBlockCarouselUpdateData(
                    methodName,
                    contentBlocks = source.map {
                        it.toMap()
                    },
                    requestId = requestId
                )
            )
        }.logOnException()
        val ids = MauiCarouselSelectorResponses.take(requestId) ?: run {
            Logger.w(
                this,
                "InAppCbCarousel: no answer to $methodName from .NET, using default behaviour"
            )
            return null
        }
        val byId = source.associateBy { it.id }
        return ids.mapNotNull { byId[it] }
    }
}

internal fun BloomreachSdkAndroid.contentBlockCarouselSelectorResponse(params: Map<String, Any?>) {
    MauiCarouselSelectorResponses.put(
        params.getRequired("requestId"),
        params.getNullSafelyArray<String>("ids") ?: emptyList()
    )
}

internal class MauiContentBlockCarouselCallback(
    override val overrideDefaultBehavior: Boolean,
    override val trackActions: Boolean,
    /** Screen density; native reports height in pixels, .NET expects device-independent units. */
    private val density: Float,
    private val update: (ContentBlockCarouselUpdateData) -> Unit
) : ContentBlockCarouselCallback {

    private fun send(data: ContentBlockCarouselUpdateData) {
        runCatching { update(data) }.logOnException()
    }

    override fun onMessageShown(
        placeholderId: String,
        contentBlock: InAppContentBlock,
        index: Int,
        count: Int
    ) {
        send(
            ContentBlockCarouselUpdateData(
                "onMessageShown",
                placeholderId,
                contentBlock.toMap(),
                index = index,
                count = count
            )
        )
    }

    override fun onMessagesChanged(count: Int, messages: List<InAppContentBlock>) {
        send(
            ContentBlockCarouselUpdateData(
                "onMessagesChanged",
                contentBlocks = messages.map {
                    it.toMap()
                },
                count = count
            )
        )
    }

    override fun onNoMessageFound(placeholderId: String) {
        send(ContentBlockCarouselUpdateData("onNoMessageFound", placeholderId))
    }

    override fun onError(
        placeholderId: String,
        contentBlock: InAppContentBlock?,
        errorMessage: String
    ) {
        send(
            ContentBlockCarouselUpdateData(
                "onError",
                placeholderId,
                contentBlock?.toMap(),
                errorMessage = errorMessage
            )
        )
    }

    override fun onCloseClicked(placeholderId: String, contentBlock: InAppContentBlock) {
        send(ContentBlockCarouselUpdateData("onCloseClicked", placeholderId, contentBlock.toMap()))
    }

    override fun onActionClicked(
        placeholderId: String,
        contentBlock: InAppContentBlock,
        action: InAppContentBlockAction
    ) {
        send(
            ContentBlockCarouselUpdateData(
                "onActionClicked",
                placeholderId,
                contentBlock.toMap(),
                action = action.toMap()
            )
        )
    }

    override fun onHeightUpdate(placeholderId: String, height: Int) {
        send(
            ContentBlockCarouselUpdateData(
                "onHeightUpdate",
                placeholderId,
                height = (
                    height /
                        density
                    ).roundToInt()
            )
        )
    }
}

/**
 * Hosts the native carousel for a MAUI handler.
 * - The carousel only sizes itself (auto-height) while its own layout params are WRAP_CONTENT; MAUI would
 *   otherwise set them.
 * - The carousel is always measured and laid out at its natural height, never at the height MAUI currently
 *   gives the host: MAUI applies a new height a frame later, and a carousel squeezed to the old height
 *   measures its next content block at that height and keeps it (the block stays cropped).
 * - Layout requests are followed by a re-measure on the next frame (as in the React Native wrapper),
 *   because a request raised while a swipe is being laid out can be dropped.
 */
internal class MauiContentBlockCarouselHost(context: Context, val carousel: View) :
    ViewGroup(context) {
    /** Set while [remeasure] runs: layout requests raised by that pass must not schedule another one (endless loop). */
    private var remeasuring = false

    // declared before init: addView below already calls requestLayout
    private val remeasure = Runnable {
        if (width == 0) return@Runnable
        remeasuring = true
        try {
            measure(
                MeasureSpec.makeMeasureSpec(width, MeasureSpec.EXACTLY),
                MeasureSpec.makeMeasureSpec(height, MeasureSpec.EXACTLY)
            )
            layout(left, top, right, bottom)
        } finally {
            remeasuring = false
        }
    }

    init {
        addView(carousel, LayoutParams(LayoutParams.MATCH_PARENT, LayoutParams.WRAP_CONTENT))
    }

    override fun onMeasure(widthMeasureSpec: Int, heightMeasureSpec: Int) {
        val width = MeasureSpec.getSize(widthMeasureSpec)
        carousel.measure(
            MeasureSpec.makeMeasureSpec(width, MeasureSpec.EXACTLY),
            MeasureSpec.makeMeasureSpec(0, MeasureSpec.UNSPECIFIED)
        )
        setMeasuredDimension(width, resolveSize(carousel.measuredHeight, heightMeasureSpec))
    }

    override fun onLayout(changed: Boolean, l: Int, t: Int, r: Int, b: Int) {
        carousel.layout(0, 0, r - l, carousel.measuredHeight)
    }

    override fun requestLayout() {
        super.requestLayout()
        // the ViewGroup constructor calls this before the fields are initialized
        @Suppress("SENSELESS_COMPARISON")
        if (remeasure == null || remeasuring) return
        removeCallbacks(remeasure)
        post(remeasure)
    }
}

internal fun BloomreachSdkAndroid.getInAppContentBlocksCarousel(
    dataMap: Map<String, Any?>,
    context: Context,
    update: (ContentBlockCarouselUpdateData) -> Unit
): MethodResultForView {
    val placeholderId = dataMap.getRequired<String>("placeholderId")
    // 0 / missing means the native default (no limit, default delay)
    val maxMessagesCount = dataMap.getNullSafely<Double>("maxMessagesCount")?.toInt()?.takeIf {
        it >
            0
    }
    val scrollDelay = dataMap.getNullSafely<Double>("scrollDelay")?.toInt()?.takeIf { it > 0 }
    val carousel =
        Exponea.getInAppContentBlocksCarousel(context, placeholderId, maxMessagesCount, scrollDelay)
            ?: return MethodResultForView.failure(
                "InApp content block carousel is not available, see logs"
            )
    val customFilter = dataMap.getNullSafely("customFilter", false) ?: false
    val customSort = dataMap.getNullSafely("customSort", false) ?: false
    if (customFilter || customSort) {
        carousel.contentBlockSelector = MauiContentBlockSelector(customFilter, customSort, update)
    }
    carousel.behaviourCallback = MauiContentBlockCarouselCallback(
        overrideDefaultBehavior = dataMap.getNullSafely("overrideDefaultBehavior", false) ?: false,
        trackActions = dataMap.getNullSafely("trackActions", true) ?: true,
        density = context.resources.displayMetrics.density.takeIf { it > 0 } ?: 1f,
        update = update
    )
    return MethodResultForView.success(MauiContentBlockCarouselHost(context, carousel))
}
