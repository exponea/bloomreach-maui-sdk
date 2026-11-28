import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResult
import com.bloomreach.sdk.maui.android.exception.BloomreachDataException
import com.bloomreach.sdk.maui.android.util.SerializeUtils.serializeData
import com.bloomreach.sdk.maui.android.util.getNullSafely
import com.bloomreach.sdk.maui.android.util.getNullSafelyArray
import com.bloomreach.sdk.maui.android.util.getRequired
import com.exponea.sdk.Exponea
import com.exponea.sdk.InAppContentBlockAvailability
import com.exponea.sdk.InAppContentBlockAvailabilityDecision
import com.exponea.sdk.InAppContentBlockInvalidateMode
import com.exponea.sdk.RuntimeInAppContentBlockController
import com.exponea.sdk.util.logOnException

// Runtime in-app content block controller: warm, query and invalidate placeholder content.
// Deadlines arrive in milliseconds, as the Android SDK expects.

private fun requireController(): RuntimeInAppContentBlockController =
    Exponea.inAppContentBlocksController?.takeIf { Exponea.isInitialized }
        ?: throw IllegalStateException(
            "In-app content blocks controller is unavailable; configure the SDK first"
        )

private fun InAppContentBlockAvailability.toMauiValue() = when (this) {
    is InAppContentBlockAvailability.Ready -> "ready"
    is InAppContentBlockAvailability.Empty -> "empty"
    // unknown future states: report as still loading rather than claiming there's no content
    else -> "loading"
}

private fun Map<String, Any?>.ids(): List<String> =
    getNullSafelyArray<String>("ids") ?: throw BloomreachDataException.missingProperty("ids")

internal fun BloomreachSdkAndroid.inAppContentBlocksPrefetch(
    params: Map<String, Any?>,
    done: (MethodResult) -> Unit
) {
    val controller = runCatching { requireController() }.getOrElse {
        done(MethodResult.failure(it.message ?: "Controller unavailable"))
        return
    }
    val deadlineMs = params.getNullSafely<Double>("deadlineMs")?.toLong()
    controller.prefetch(params.ids(), deadlineMs) { availability ->
        runCatching {
            done(
                MethodResult.success(
                    serializeData(
                        availability.mapValues {
                            it.value.toMauiValue()
                        }
                    )
                )
            )
        }.logOnException()
    }
}

internal fun BloomreachSdkAndroid.inAppContentBlocksAvailability(
    params: Map<String, Any?>,
    done: (MethodResult) -> Unit
) {
    val controller = runCatching { requireController() }.getOrElse {
        done(MethodResult.failure(it.message ?: "Controller unavailable"))
        return
    }
    val id = params.getRequired<String>("id")
    val deadlineMs = params.getRequired<Double>("deadlineMs").toLong()
    controller.availability(id, deadlineMs) { decision ->
        runCatching {
            val result = when (decision) {
                is InAppContentBlockAvailabilityDecision.Resolved ->
                    mapOf(
                        "status" to "resolved",
                        "availability" to decision.availability.toMauiValue()
                    )
                else -> mapOf("status" to "timedOut")
            }
            done(MethodResult.success(serializeData(result)))
        }.logOnException()
    }
}

internal fun BloomreachSdkAndroid.inAppContentBlocksInvalidate(params: Map<String, Any?>) {
    val mode = when (val raw = params.getNullSafely<String>("mode") ?: "eager") {
        "eager" -> InAppContentBlockInvalidateMode.EAGER
        "lazy" -> InAppContentBlockInvalidateMode.LAZY
        else -> throw BloomreachDataException.invalidValue("mode", raw)
    }
    requireController().invalidate(
        params.ids(),
        params.getNullSafely<String>("reason") ?: "maui",
        mode
    )
}
