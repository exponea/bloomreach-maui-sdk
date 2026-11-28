import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResult
import com.bloomreach.sdk.maui.android.util.SerializeUtils.serializeData
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.LoggerCallback
import com.exponea.sdk.util.Logger

/**
 * Forwards native SDK log entries to .NET. A single native callback is installed; the .NET side fans out
 * to any number of registered handlers.
 */
internal object MauiLoggerBridge {
    @Volatile
    var callback: LoggerCallback? = null

    // Delivering an entry must not produce further entries for the same thread (e.g. a failure being logged).
    private val delivering = ThreadLocal<Boolean>()

    fun create(done: (MethodResult) -> Unit) = object : LoggerCallback {
        override fun onLog(level: Logger.Level, message: String, throwable: Throwable?) {
            // Native Android notifies callbacks for every level; match iOS and the log output by
            // only forwarding entries at or above the configured SDK log level.
            if (level == Logger.Level.OFF || Exponea.loggerLevel.value > level.value) return
            if (delivering.get() == true) return
            delivering.set(true)
            try {
                val entry = mutableMapOf<String, Any>(
                    "level" to level.toMauiValue(),
                    "message" to message
                )
                throwable?.let { entry["throwable"] = it.stackTraceToString() }
                done(MethodResult.success(serializeData(entry)))
            } catch (_: Throwable) {
                // never let logging break the SDK
            } finally {
                delivering.set(false)
            }
        }
    }

    private fun Logger.Level.toMauiValue() = when (this) {
        Logger.Level.OFF -> "off"
        Logger.Level.ERROR -> "error"
        Logger.Level.WARN -> "warning"
        Logger.Level.INFO -> "info"
        Logger.Level.DEBUG -> "debug"
        Logger.Level.VERBOSE -> "verbose"
    }
}

internal fun BloomreachSdkAndroid.registerLoggerCallback(done: (MethodResult) -> Unit) {
    unregisterLoggerCallback()
    val callback = MauiLoggerBridge.create(done)
    MauiLoggerBridge.callback = callback
    Exponea.registerLoggerCallback(callback)
}

internal fun BloomreachSdkAndroid.unregisterLoggerCallback() {
    MauiLoggerBridge.callback?.let { Exponea.unregisterLoggerCallback(it) }
    MauiLoggerBridge.callback = null
}
