import android.content.Context
import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResultForView
import com.exponea.sdk.Exponea
import com.exponea.sdk.util.logOnException

internal fun BloomreachSdkAndroid.getInAppContentBlocksPlaceholder(
    placeholderId: String?,
    context: Context,
    heightUpdateCallback: (Int) -> Unit
): MethodResultForView {
    if (placeholderId == null) {
        return MethodResultForView.failure("Placeholder ID is null")
    }
    val placeholderView = Exponea.getInAppContentBlocksPlaceholder(placeholderId, context)
    return if (placeholderView == null) {
        MethodResultForView.failure("InApp content block placeholder is not available, see logs")
    } else {
//        placeholderView.setOnContentReadyListener {
//            runCatching {
//                heightUpdateCallback(placeholderView.height)
//            }.logOnException()
//        }
        MethodResultForView.success(placeholderView)
    }
}