import android.content.Context
import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResultForView
import com.bloomreach.sdk.maui.android.exception.BloomreachDataException
import com.bloomreach.sdk.maui.android.util.InAppContentBlockActionParser
import com.bloomreach.sdk.maui.android.util.InAppContentBlockParser
import com.bloomreach.sdk.maui.android.util.getNullSafely
import com.bloomreach.sdk.maui.android.util.getRequired
import com.bloomreach.sdk.maui.android.util.parseFrom
import com.bloomreach.sdk.maui.android.util.toMap
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.InAppContentBlock
import com.exponea.sdk.models.InAppContentBlockAction
import com.exponea.sdk.models.InAppContentBlockCallback
import com.exponea.sdk.util.logOnException
import com.exponea.sdk.view.InAppContentBlockPlaceholderView

internal fun BloomreachSdkAndroid.getInAppContentBlocksPlaceholder(
    dataMap: Map<String, Any?>,
    context: Context,
    actionUpdateCallback: (InAppContentBlockUpdateData) -> Unit
): MethodResultForView {
    val placeholderId = dataMap.getRequired<String>("placeholderId")
    val invokeDefault = dataMap.getNullSafely("invokeDefault", true) ?: true
    val placeholderView = Exponea.getInAppContentBlocksPlaceholder(placeholderId, context)
    return if (placeholderView == null) {
        MethodResultForView.failure("InApp content block placeholder is not available, see logs")
    } else {
        registerBehaviours(placeholderView, placeholderId, invokeDefault, actionUpdateCallback)
        refreshOnceContentBlockListLoads(placeholderView, placeholderId)
        MethodResultForView.success(placeholderView)
    }
}

/**
 * Native 5.5.0 resolves a placeholder against the content block list known when the view loads and keeps that
 * result. A placeholder shown while the list is still being fetched after configuration would stay empty, so until
 * a list has been confirmed for this integration, each new placeholder runs a runtime prefetch (which fetches the
 * list when it has no blocks for the id) and loads again once it completes.
 */
internal object ContentBlockListState {
    @Volatile
    var loaded = false
}

private fun refreshOnceContentBlockListLoads(
    placeholderView: InAppContentBlockPlaceholderView,
    placeholderId: String
) {
    if (ContentBlockListState.loaded) return
    val controller =
        Exponea.inAppContentBlocksController?.takeIf { Exponea.isInitialized } ?: return
    // The callback runs on the main thread. Its availability is not used: it can report Empty while personalized
    // content is still loading. The view's own load fetches what it needs and skips content it already shows.
    controller.prefetch(listOf(placeholderId)) {
        if (!Exponea.isInitialized) return@prefetch
        ContentBlockListState.loaded = true
        placeholderView.refreshContent()
    }
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockClick(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val actionMap = params.action ?: throw BloomreachDataException.missingProperty("action")
    val action = InAppContentBlockActionParser.parseFrom(actionMap)
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    Exponea.trackInAppContentBlockClick(
        placeholderId,
        action,
        contentBlock
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockClickWithoutTrackingConsent(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val actionMap = params.action ?: throw BloomreachDataException.missingProperty("action")
    val action = InAppContentBlockActionParser.parseFrom(actionMap)
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    Exponea.trackInAppContentBlockClickWithoutTrackingConsent(
        placeholderId,
        action,
        contentBlock
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockClose(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    Exponea.trackInAppContentBlockClose(
        placeholderId,
        contentBlock
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockCloseWithoutTrackingConsent(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    Exponea.trackInAppContentBlockCloseWithoutTrackingConsent(
        placeholderId,
        contentBlock
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockShown(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    Exponea.trackInAppContentBlockShown(
        placeholderId,
        contentBlock
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockShownWithoutTrackingConsent(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    Exponea.trackInAppContentBlockShownWithoutTrackingConsent(
        placeholderId,
        contentBlock
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockError(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    val errorMessage =
        params.errorMessage ?: throw BloomreachDataException.missingProperty("errorMessage")
    Exponea.trackInAppContentBlockError(
        placeholderId,
        contentBlock,
        errorMessage
    )
}

internal fun BloomreachSdkAndroid.trackInAppContentBlockErrorWithoutTrackingConsent(
    params: InAppContentBlockActionData?
) {
    val placeholderId =
        params?.placeholderId ?: throw BloomreachDataException.missingProperty("placeholderId")
    val contentBlockMap =
        params.contentBlock ?: throw BloomreachDataException.missingProperty("contentBlock")
    val contentBlock = InAppContentBlockParser.parseFrom(contentBlockMap)
    val errorMessage =
        params.errorMessage ?: throw BloomreachDataException.missingProperty("errorMessage")
    Exponea.trackInAppContentBlockErrorWithoutTrackingConsent(
        placeholderId,
        contentBlock,
        errorMessage
    )
}

internal fun registerBehaviours(
    placeholderView: InAppContentBlockPlaceholderView,
    placeholderId: String,
    invokeDefault: Boolean,
    actionUpdateCallback: (InAppContentBlockUpdateData) -> Unit
) {
    val origBehaviour = placeholderView.behaviourCallback
    placeholderView.behaviourCallback = object : InAppContentBlockCallback {
        override fun onActionClicked(
            placeholderId: String,
            contentBlock: InAppContentBlock,
            action: InAppContentBlockAction
        ) {
            if (invokeDefault) {
                origBehaviour.onActionClicked(placeholderId, contentBlock, action)
            }
            runCatching {
                actionUpdateCallback(
                    InAppContentBlockUpdateData.onActionClicked(
                        placeholderId,
                        contentBlock,
                        action
                    )
                )
            }.logOnException()
        }

        override fun onCloseClicked(placeholderId: String, contentBlock: InAppContentBlock) {
            if (invokeDefault) {
                origBehaviour.onCloseClicked(placeholderId, contentBlock)
            }
            runCatching {
                actionUpdateCallback(
                    InAppContentBlockUpdateData.onCloseClicked(
                        placeholderId,
                        contentBlock
                    )
                )
            }.logOnException()
        }

        override fun onError(
            placeholderId: String,
            contentBlock: InAppContentBlock?,
            errorMessage: String
        ) {
            if (invokeDefault) {
                origBehaviour.onError(placeholderId, contentBlock, errorMessage)
            }
            runCatching {
                actionUpdateCallback(
                    InAppContentBlockUpdateData.onError(
                        placeholderId,
                        contentBlock,
                        errorMessage
                    )
                )
            }.logOnException()
        }

        override fun onMessageShown(placeholderId: String, contentBlock: InAppContentBlock) {
            if (invokeDefault) {
                origBehaviour.onMessageShown(placeholderId, contentBlock)
            }
            runCatching {
                actionUpdateCallback(
                    InAppContentBlockUpdateData.onMessageShown(
                        placeholderId,
                        contentBlock
                    )
                )
            }.logOnException()
        }

        override fun onNoMessageFound(placeholderId: String) {
            if (invokeDefault) {
                origBehaviour.onNoMessageFound(placeholderId)
            }
            runCatching {
                actionUpdateCallback(
                    InAppContentBlockUpdateData.onNoMessageFound(
                        placeholderId
                    )
                )
            }.logOnException()
        }
    }
    placeholderView.setOnContentReadyListener { contentReady ->
        runCatching {
            actionUpdateCallback(
                InAppContentBlockUpdateData.onContentReady(
                    placeholderId,
                    contentReady
                )
            )
        }.logOnException()
    }
}

/**
 * Simple class to represents JSON structure from MAUI part for InAppCB API methods
 */
internal data class InAppContentBlockActionData(
    var placeholderId: String?,
    val contentBlock: Map<String, Any>?,
    val action: Map<String, Any>?,
    var errorMessage: String?
)

/**
 * Simple class to represents JSON structure for MAUI part to inform about callbacks update
 */
internal data class InAppContentBlockUpdateData(
    val methodName: String,
    val placeholderId: String,
    val contentBlock: Map<String, Any>?,
    val action: Map<String, Any>?,
    val errorMessage: String?,
    val contentReadyUpdate: Boolean?
) {
    companion object {
        fun onActionClicked(
            placeholderId: String,
            contentBlock: InAppContentBlock,
            action: InAppContentBlockAction
        ): InAppContentBlockUpdateData = InAppContentBlockUpdateData(
            "onActionClicked",
            placeholderId,
            contentBlock.toMap(),
            action.toMap(),
            null,
            null
        )

        fun onCloseClicked(
            placeholderId: String,
            contentBlock: InAppContentBlock
        ): InAppContentBlockUpdateData = InAppContentBlockUpdateData(
            "onCloseClicked",
            placeholderId,
            contentBlock.toMap(),
            null,
            null,
            null
        )

        fun onError(
            placeholderId: String,
            contentBlock: InAppContentBlock?,
            errorMessage: String
        ): InAppContentBlockUpdateData = InAppContentBlockUpdateData(
            "onError",
            placeholderId,
            contentBlock?.toMap(),
            null,
            errorMessage,
            null
        )

        fun onMessageShown(
            placeholderId: String,
            contentBlock: InAppContentBlock
        ): InAppContentBlockUpdateData = InAppContentBlockUpdateData(
            "onMessageShown",
            placeholderId,
            contentBlock.toMap(),
            null,
            null,
            null
        )

        fun onNoMessageFound(placeholderId: String): InAppContentBlockUpdateData =
            InAppContentBlockUpdateData(
                "onNoMessageFound",
                placeholderId,
                null,
                null,
                null,
                null
            )

        fun onContentReady(
            placeholderId: String,
            contentReady: Boolean
        ): InAppContentBlockUpdateData = InAppContentBlockUpdateData(
            "onContentReady",
            placeholderId,
            null,
            null,
            null,
            contentReady
        )
    }
}
