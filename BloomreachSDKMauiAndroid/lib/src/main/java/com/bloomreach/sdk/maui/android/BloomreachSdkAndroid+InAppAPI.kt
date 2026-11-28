import android.content.Context
import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResult
import com.bloomreach.sdk.maui.android.exception.BloomreachDataException
import com.bloomreach.sdk.maui.android.util.InAppMessageParser
import com.bloomreach.sdk.maui.android.util.SerializeUtils
import com.bloomreach.sdk.maui.android.util.getNullSafely
import com.bloomreach.sdk.maui.android.util.parseFrom
import com.bloomreach.sdk.maui.android.util.toMap
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.InAppMessage
import com.exponea.sdk.models.InAppMessageButton
import com.exponea.sdk.models.InAppMessageCallback
import com.exponea.sdk.util.logOnException

internal fun BloomreachSdkAndroid.trackInAppMessageClick(params: InAppMessageAction?) {
    val messageJson = params?.message ?: throw BloomreachDataException.missingProperty("message")
    val message = InAppMessageParser.parseFrom(SerializeUtils.parseAsMap(messageJson))
    val buttonText = params.buttonText
    val buttonLink = params.buttonLink
    Exponea.trackInAppMessageClick(
        message,
        buttonText,
        buttonLink
    )
}

internal fun BloomreachSdkAndroid.trackInAppMessageClickWithoutTrackingConsent(
    params: InAppMessageAction?
) {
    val messageJson = params?.message ?: throw BloomreachDataException.missingProperty("message")
    val message = InAppMessageParser.parseFrom(SerializeUtils.parseAsMap(messageJson))
    val buttonText = params.buttonText
    val buttonLink = params.buttonLink
    Exponea.trackInAppMessageClickWithoutTrackingConsent(
        message,
        buttonText,
        buttonLink
    )
}

internal fun BloomreachSdkAndroid.trackInAppMessageClose(params: InAppMessageAction?) {
    val messageJson = params?.message ?: throw BloomreachDataException.missingProperty("message")
    val message = InAppMessageParser.parseFrom(SerializeUtils.parseAsMap(messageJson))
    val interaction = params.isUserInteraction
    Exponea.trackInAppMessageClose(
        message,
        params.buttonText,
        interaction
    )
}

internal fun BloomreachSdkAndroid.trackInAppMessageCloseWithoutTrackingConsent(
    params: InAppMessageAction?
) {
    val messageJson = params?.message ?: throw BloomreachDataException.missingProperty("message")
    val message = InAppMessageParser.parseFrom(SerializeUtils.parseAsMap(messageJson))
    val interaction = params.isUserInteraction
    Exponea.trackInAppMessageCloseWithoutTrackingConsent(
        message,
        params.buttonText,
        interaction
    )
}

internal fun BloomreachSdkAndroid.setInAppMessageActionCallback(
    params: Map<String, Any?>,
    callback: (MethodResult) -> Unit
) {
    val overrideDefaultBehaviorFlag = params.getNullSafely("overrideDefaultBehavior", false)!!
    val trackActionsFlag = params.getNullSafely("trackActions", true)!!
    Exponea.inAppMessageActionCallback = object : InAppMessageCallback {
        override val overrideDefaultBehavior: Boolean
            get() = overrideDefaultBehaviorFlag
        override var trackActions: Boolean
            get() = trackActionsFlag
            set(_) {}

        override fun inAppMessageShown(message: InAppMessage, context: Context) {
            emit("show", message)
        }

        override fun inAppMessageError(
            message: InAppMessage?,
            errorMessage: String,
            context: Context
        ) {
            emit("error", message, errorMessage = errorMessage)
        }

        override fun inAppMessageClickAction(
            message: InAppMessage,
            button: InAppMessageButton,
            context: Context
        ) {
            emit("action", message, button, interaction = true)
        }

        override fun inAppMessageCloseAction(
            message: InAppMessage,
            button: InAppMessageButton?,
            interaction: Boolean,
            context: Context
        ) {
            emit("close", message, button, interaction)
        }

        private fun emit(
            type: String,
            message: InAppMessage?,
            button: InAppMessageButton? = null,
            interaction: Boolean? = null,
            errorMessage: String? = null
        ) {
            runCatching {
                val action = InAppMessageAction().apply {
                    this.type = type
                    this.message = message?.let { SerializeUtils.serializeData(it.toMap()) }
                    this.buttonLink = button?.url
                    this.buttonText = button?.text
                    this.isUserInteraction = interaction
                    this.errorMessage = errorMessage
                }
                callback.invoke(MethodResult.success(SerializeUtils.serializeData(action)))
            }.logOnException()
        }
    }
}

// Mirrors the native default delegate: SDK handles actions and tracks them
private object DefaultInAppMessageCallback : InAppMessageCallback {
    override val overrideDefaultBehavior = false
    override var trackActions = true
    override fun inAppMessageShown(message: InAppMessage, context: Context) {}
    override fun inAppMessageError(message: InAppMessage?, errorMessage: String, context: Context) {
        // nothing to do by default; the native SDK logs the error
    }
    override fun inAppMessageClickAction(
        message: InAppMessage,
        button: InAppMessageButton,
        context: Context
    ) {}
    override fun inAppMessageCloseAction(
        message: InAppMessage,
        button: InAppMessageButton?,
        interaction: Boolean,
        context: Context
    ) {}
}

internal fun BloomreachSdkAndroid.removeInAppMessageCallback() {
    Exponea.inAppMessageActionCallback = DefaultInAppMessageCallback
}

/**
 * Simple class to represents JSON structure for some InApp API methods
 */
internal class InAppMessageAction {
    // show, action, close or error; tracking calls from MAUI don't send it
    var type: String? = null
    var errorMessage: String? = null
    var message: String? = null
    var buttonText: String? = null
    var buttonLink: String? = null
    var isUserInteraction: Boolean? = null
}
