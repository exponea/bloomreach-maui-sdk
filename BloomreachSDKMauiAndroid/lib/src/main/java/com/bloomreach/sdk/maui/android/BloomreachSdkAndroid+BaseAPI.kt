import MauiSegmentationRegistry
import android.content.Context
import android.graphics.Color
import androidx.core.content.ContextCompat
import com.bloomreach.sdk.maui.android.BloomreachSdkAndroid
import com.bloomreach.sdk.maui.android.MethodResult
import com.bloomreach.sdk.maui.android.exception.BloomreachDataException
import com.bloomreach.sdk.maui.android.exception.BloomreachException
import com.bloomreach.sdk.maui.android.util.ForegroundActivityTracker
import com.bloomreach.sdk.maui.android.util.SerializeUtils.serializeData
import com.bloomreach.sdk.maui.android.util.filterValueIsInstance
import com.bloomreach.sdk.maui.android.util.getNullSafely
import com.bloomreach.sdk.maui.android.util.getNullSafelyArray
import com.bloomreach.sdk.maui.android.util.getNullSafelyMap
import com.bloomreach.sdk.maui.android.util.getRequired
import com.exponea.sdk.Exponea
import com.exponea.sdk.models.CustomerIdentity
import com.exponea.sdk.models.EventType
import com.exponea.sdk.models.ExponeaConfiguration
import com.exponea.sdk.models.ExponeaProject
import com.exponea.sdk.models.FlushMode
import com.exponea.sdk.models.FlushPeriod
import com.exponea.sdk.models.SdkAuthCallback
import com.exponea.sdk.models.SdkAuthError
import com.exponea.sdk.models.StreamConfig
import com.exponea.sdk.util.Logger
import com.exponea.sdk.util.logOnException
import java.util.concurrent.TimeUnit

internal fun BloomreachSdkAndroid.anonymize(params: Map<String, Any?>) {
    // integrations given without a base URL use the SDK default, as in the native SDK
    val defaultBaseUrl = "https://api.exponea.com"
    params.getNullSafelyMap<Any>("stream")?.let { stream ->
        // switch to an event stream; project route maps don't apply to streams
        if (params.getNullSafelyMap<Any>("projectMapping")?.isNotEmpty() == true) {
            Logger.w(this, "Project mapping is ignored when anonymizing into an event stream")
        }
        Exponea.anonymize(
            integrationConfig = StreamConfig(
                baseUrl = stream.getNullSafely("baseUrl") ?: defaultBaseUrl,
                streamId = stream.getRequired("streamId")
            ),
            exponeaConfigurationOverrides = null
        )
        return
    }
    val project = params.getNullSafelyMap<Any>("project")?.let {
        parseExponeaProject(it, defaultBaseUrl)
    }
    val projectMappings = params.getNullSafelyMap<Any>("projectMapping")?.let {
        val mapping: HashMap<EventType, List<ExponeaProject>> = hashMapOf()
        it.forEach { (eventTypeString, projectListAny) ->
            try {
                val eventType = parseEventType(eventTypeString)
                val projectList = projectListAny as List<Map<String, Any?>>
                mapping[eventType] = projectList.map {
                    parseExponeaProject(it, project?.baseUrl ?: defaultBaseUrl)
                }
            } catch (e: Exception) {
                throw BloomreachDataException(
                    "Invalid project definition for event type $eventTypeString",
                    e
                )
            }
        }
        mapping
    }
    Exponea.anonymize(
        exponeaProject = project,
        projectRouteMap = projectMappings
    )
}

internal fun BloomreachSdkAndroid.setCheckPushSetup(enabled: Boolean) {
    Exponea.checkPushSetup = enabled
}

internal fun BloomreachSdkAndroid.getCheckPushSetup(): Boolean = Exponea.checkPushSetup

internal fun parseProjectRouteMap(
    map: Map<String, Any>,
    defaultBaseUrl: String
): Map<EventType, List<ExponeaProject>> {
    val mapping: HashMap<EventType, List<ExponeaProject>> = hashMapOf()
    for ((eventTypeString, projectListAny) in map) {
        try {
            val eventType = parseEventType(eventTypeString)
            val projectList = projectListAny as List<Map<String, Any?>>
            mapping[eventType] = projectList.map {
                parseExponeaProject(it, defaultBaseUrl)
            }
        } catch (e: Exception) {
            throw BloomreachDataException(
                "Invalid project definition for event type $eventTypeString",
                e
            )
        }
    }
    return mapping
}

private fun parseEventType(eventTypeString: String): EventType = when (eventTypeString) {
    "install" -> EventType.INSTALL
    "session_start" -> EventType.SESSION_START
    "session_end" -> EventType.SESSION_END
    "track_event" -> EventType.TRACK_EVENT
    "track_customer" -> EventType.TRACK_CUSTOMER
    "payment" -> EventType.PAYMENT
    "push_token" -> EventType.PUSH_TOKEN
    "push_delivered" -> EventType.PUSH_DELIVERED
    "push_opened" -> EventType.PUSH_OPENED
    "campaign_click" -> EventType.CAMPAIGN_CLICK
    "banner" -> EventType.BANNER
    else -> throw BloomreachDataException.invalidValue("EventType", eventTypeString)
}

private fun parseExponeaProject(it: Map<String, Any?>, defaultBaseUrl: String) = ExponeaProject(
    baseUrl = it.getNullSafely("baseUrl") ?: defaultBaseUrl,
    projectToken = it.getRequired("projectToken"),
    authorization = it.getNullSafely<String>("authorization")?.let(::toAuthorizationHeader),
    inAppContentBlockPlaceholdersAutoLoad =
    it.getNullSafelyArray("inAppContentBlockPlaceholdersAutoLoad")
        ?: emptyList()
)

private fun toAuthorizationHeader(token: String): String =
    if (token.startsWith("Token ") || token.startsWith("Basic ")) token else "Token $token"

internal fun BloomreachSdkAndroid.configure(context: Context, params: Map<String, Any?>) {
    val streamId = params.getNullSafely<String>("streamId")?.takeIf { it.isNotBlank() }
    val configuration = ExponeaConfiguration().apply {
        if (streamId != null) {
            // Event streams (Data Hub): authorized per customer with SDK auth tokens (JWT), no project token.
            integrationConfig = params.getNullSafely<String>("baseUrl")
                ?.let { StreamConfig(baseUrl = it, streamId = streamId) }
                ?: StreamConfig(streamId = streamId)
        } else {
            projectToken = params.getRequired("projectToken")
            params.getNullSafely<String>("baseUrl")?.let {
                baseURL = it
            }
            params.getNullSafelyMap<Any>("projectRouteMap")?.let {
                projectRouteMap = parseProjectRouteMap(it, baseURL)
            }
            authorization = toAuthorizationHeader(
                params.getNullSafely<String>("authorization")?.takeIf { it.isNotBlank() }
                    ?: throw BloomreachDataException(
                        "Property 'authorization' is required for project configuration"
                    )
            )
        }
        params.getNullSafely<String>("httpLoggingLevel")?.let {
            httpLoggingLevel = parseHttpLoggingLevel(it)
        }
        params.getNullSafely<Double>("maxTries")?.let {
            maxTries = it.toInt()
        }
        params.getNullSafely<Double>("sessionTimeout")?.let {
            sessionTimeout = it
        }
        params.getNullSafely<Double>("campaignTTL")?.let {
            campaignTTL = it
        }
        params.getNullSafely<Boolean>("automaticSessionTracking")?.let {
            automaticSessionTracking = it
        }
        params.getNullSafely<Boolean>("automaticPushNotification")?.let {
            automaticPushNotification = it
        }
        params.getNullSafely<String>("pushIcon")?.let {
            val iconId = findDrawableId(context, it)
            if (iconId > 0) {
                pushIcon = iconId
            } else {
                Logger.w(this, "Push icon '$it' not found in drawable or mipmap resources")
            }
        }
        params.getNullSafely<Double>("pushAccentColor")?.let {
            pushAccentColor = it.toInt()
        }
        params.getNullSafely<String>("pushAccentColorRGBA")?.let {
            pushAccentColor = parseRgbaColor(it)
        }
        params.getNullSafely<String>("pushAccentColorName")?.let {
            val colorId = context.resources.getIdentifier(it, "color", context.packageName)
            if (colorId > 0) {
                pushAccentColor = ContextCompat.getColor(context, colorId)
            } else {
                Logger.w(this, "Push accent color '$it' not found in color resources")
            }
        }
        params.getNullSafely<Boolean>("requirePushAuthorization")?.let {
            requirePushAuthorization = it
        }
        params.getNullSafely<Boolean>("allowWebViewCookies")?.let {
            allowWebViewCookies = it
        }
        params.getNullSafely<String>("pushChannelName")?.let {
            pushChannelName = it
        }
        params.getNullSafely<String>("pushChannelDescription")?.let {
            pushChannelDescription = it
        }
        params.getNullSafely<String>("pushChannelId")?.let {
            pushChannelId = it
        }
        params.getNullSafely<Double>("pushNotificationImportance")?.let {
            pushNotificationImportance = it.toInt()
        }
        params.getNullSafelyMap<Any>("defaultProperties")?.let {
            defaultProperties = HashMap(it)
        }
        params.getNullSafely<String>("tokenTrackFrequency")?.let {
            tokenTrackFrequency = parseTokenTrackFrequency(it)
        }
        params.getNullSafely<Boolean>("allowDefaultCustomerProperties")?.let {
            allowDefaultCustomerProperties = it
        }
        params.getNullSafely<Boolean>("advancedAuthEnabled")?.let {
            advancedAuthEnabled = it
        }
        params.getNullSafelyArray<String>("inAppContentBlockPlaceholdersAutoLoad")?.let {
            inAppContentBlockPlaceholdersAutoLoad = it
        }
        params.getNullSafely<Boolean>("manualSessionAutoClose")?.let {
            manualSessionAutoClose = it
        }
        params.getNullSafely<String>("applicationId")?.takeIf { it.isNotEmpty() }?.let {
            applicationId = it
        }
        params.getNullSafely<Boolean>("regenerateDeviceIdOnAnonymize")?.let {
            regenerateDeviceIdOnAnonymize = it
        }
    }
    val customerIdentity = params.getNullSafelyMap<Any>("customerIdentity")?.let {
        CustomerIdentity(
            customerIds = HashMap(it.getNullSafelyMap<String>("customerIds") ?: emptyMap()),
            sdkAuthToken = it.getNullSafely<String>("sdkAuthToken")
        )
    }
    ContentBlockListState.loaded = false
    // a started activity lets the SDK show in-app messages without waiting for the next activity resume
    val initContext = ForegroundActivityTracker.current ?: context
    if (customerIdentity == null) {
        Exponea.init(context = initContext, configuration = configuration)
    } else {
        Exponea.init(
            context = initContext,
            configuration = configuration,
            customerIdentity = customerIdentity
        )
    }
    if (!Exponea.isInitialized) {
        throw BloomreachException("SDK failed to initialize, see native logs for details")
    }
}

internal fun parseRgbaColor(rgba: String): Int {
    val channels = rgba.split(",").map { it.trim().toIntOrNull() }
    if (channels.size != 4 || channels.any { it == null || it !in 0..255 }) {
        throw BloomreachDataException.invalidValue("pushAccentColorRGBA", rgba)
    }
    return Color.argb(channels[3]!!, channels[0]!!, channels[1]!!, channels[2]!!)
}

fun parseTokenTrackFrequency(source: String): ExponeaConfiguration.TokenFrequency = when (source) {
    "token_change" -> ExponeaConfiguration.TokenFrequency.ON_TOKEN_CHANGE
    "daily" -> ExponeaConfiguration.TokenFrequency.DAILY
    "every_launch" -> ExponeaConfiguration.TokenFrequency.EVERY_LAUNCH
    else -> throw BloomreachDataException.invalidValue("TokenFrequency", source)
}

fun findDrawableId(context: Context, drawableName: String): Int {
    val drawableId = context.resources.getIdentifier(drawableName, "drawable", context.packageName)
    if (drawableId > 0) {
        return drawableId
    }
    return context.resources.getIdentifier(drawableName, "mipmap", context.packageName)
}

fun parseHttpLoggingLevel(source: String): ExponeaConfiguration.HttpLoggingLevel = when (source) {
    "body" -> ExponeaConfiguration.HttpLoggingLevel.BODY
    "headers" -> ExponeaConfiguration.HttpLoggingLevel.HEADERS
    "basic" -> ExponeaConfiguration.HttpLoggingLevel.BASIC
    "none" -> ExponeaConfiguration.HttpLoggingLevel.NONE
    else -> throw BloomreachDataException.invalidValue("HttpLoggingLevel", source)
}

internal fun BloomreachSdkAndroid.getCustomerCookie(): String? = Exponea.customerCookie

internal fun BloomreachSdkAndroid.getDefaultProperties(): HashMap<String, Any> =
    Exponea.defaultProperties

internal fun BloomreachSdkAndroid.setDefaultProperties(params: Map<String, Any?>) {
    Exponea.defaultProperties = HashMap(params.filterValueIsInstance(Any::class.java))
}

internal fun BloomreachSdkAndroid.getFlushMode(): String = when (Exponea.flushMode) {
    FlushMode.APP_CLOSE -> "app_close"
    FlushMode.PERIOD -> "period"
    FlushMode.MANUAL -> "manual"
    FlushMode.IMMEDIATE -> "immediate"
}

internal fun BloomreachSdkAndroid.setFlushMode(source: String) {
    Exponea.flushMode = when (source) {
        "app_close" -> FlushMode.APP_CLOSE
        "period" -> FlushMode.PERIOD
        "manual" -> FlushMode.MANUAL
        "immediate" -> FlushMode.IMMEDIATE
        else -> throw BloomreachDataException.invalidValue("flushMode", source)
    }
}

internal fun BloomreachSdkAndroid.getFlushPeriod(): Long =
    Exponea.flushPeriod.timeUnit.toMillis(Exponea.flushPeriod.amount)

internal fun BloomreachSdkAndroid.setFlushPeriod(millis: Long) {
    Exponea.flushPeriod = FlushPeriod(millis, TimeUnit.MILLISECONDS)
}

internal fun BloomreachSdkAndroid.identifyCustomer(params: Map<String, Any?>) {
    val customerIds = params.getNullSafelyMap<String>("customerIds") ?: emptyMap()
    val customerProperties = params.getNullSafelyMap<Any>("properties") ?: emptyMap()
    Exponea.identifyCustomer(
        customerIdentity = CustomerIdentity(
            customerIds = HashMap(customerIds),
            sdkAuthToken = params.getNullSafely<String>("sdkAuthToken")
        ),
        properties = HashMap(customerProperties)
    )
}

internal fun BloomreachSdkAndroid.isAutomaticSessionTracking(): Boolean =
    Exponea.isAutomaticSessionTracking

internal fun BloomreachSdkAndroid.setAutomaticSessionTracking(enabled: Boolean) {
    Exponea.isAutomaticSessionTracking = enabled
}

internal fun BloomreachSdkAndroid.isAutoPushNotification(): Boolean = Exponea.isAutoPushNotification

internal fun BloomreachSdkAndroid.isConfigured(): Boolean = Exponea.isInitialized

internal fun BloomreachSdkAndroid.getLogLevel(): String = when (Exponea.loggerLevel) {
    Logger.Level.OFF -> "off"
    Logger.Level.ERROR -> "error"
    Logger.Level.WARN -> "warning"
    Logger.Level.INFO -> "info"
    Logger.Level.DEBUG -> "debug"
    Logger.Level.VERBOSE -> "verbose"
}

internal fun BloomreachSdkAndroid.setLogLevel(params: String) {
    Exponea.loggerLevel = when (params) {
        "off" -> Logger.Level.OFF
        "error" -> Logger.Level.ERROR
        "warning" -> Logger.Level.WARN
        "info" -> Logger.Level.INFO
        "debug" -> Logger.Level.DEBUG
        "verbose" -> Logger.Level.VERBOSE
        else -> throw BloomreachDataException.invalidValue("logLevel", params)
    }
}

// MAUI exchanges the session timeout in milliseconds, the native SDK keeps seconds
internal fun BloomreachSdkAndroid.getSessionTimeout(): Long =
    (Exponea.sessionTimeout * 1000).toLong()

internal fun BloomreachSdkAndroid.setSessionTimeout(millis: Double) {
    Exponea.sessionTimeout = millis / 1000.0
}

internal fun BloomreachSdkAndroid.getTokenTrackFrequency(): String =
    when (Exponea.tokenTrackFrequency) {
        ExponeaConfiguration.TokenFrequency.ON_TOKEN_CHANGE -> "token_change"
        ExponeaConfiguration.TokenFrequency.EVERY_LAUNCH -> "every_launch"
        ExponeaConfiguration.TokenFrequency.DAILY -> "daily"
    }

internal fun BloomreachSdkAndroid.flushData(done: (Boolean) -> Unit) {
    Exponea.flushData {
        runCatching {
            done(it.isSuccess)
        }.logOnException()
    }
}
internal fun BloomreachSdkAndroid.stopIntegration(done: (Boolean) -> Unit) {
    if (!Exponea.isInitialized) {
        // Native SDK never calls back when not initialized; report failure instead of hanging.
        done(false)
        return
    }
    Exponea.stopIntegration {
        MauiSegmentationRegistry.releaseAll()
        ContentBlockListState.loaded = false
        runCatching { done(true) }.logOnException()
    }
}

internal fun BloomreachSdkAndroid.clearLocalCustomerData() {
    if (Exponea.isInitialized) {
        throw IllegalStateException(
            "ClearLocalCustomerData is unavailable while the SDK integration is running; call StopIntegration first"
        )
    }
    Exponea.clearLocalCustomerData()
}

internal fun BloomreachSdkAndroid.setSdkAuthToken(token: String?) {
    Exponea.setSdkAuthToken(token ?: throw BloomreachDataException.missingProperty("token"))
}

/**
 * Forwards SDK auth (JWT) errors to .NET so the app can supply a new token with SetSdkAuthToken.
 */
internal fun BloomreachSdkAndroid.setSdkAuthErrorCallback(done: (MethodResult) -> Unit) {
    Exponea.sdkAuthCallback = object : SdkAuthCallback {
        override fun onAuthFailure(error: SdkAuthError) {
            runCatching {
                done(
                    MethodResult.success(
                        serializeData(
                            mapOf(
                                "errorCode" to error.errorCode.name,
                                "customerIds" to error.customerIds.filterValues { it != null }
                            )
                        )
                    )
                )
            }.logOnException()
        }
    }
}

internal fun BloomreachSdkAndroid.removeSdkAuthErrorCallback() {
    Exponea.sdkAuthCallback = null
}
