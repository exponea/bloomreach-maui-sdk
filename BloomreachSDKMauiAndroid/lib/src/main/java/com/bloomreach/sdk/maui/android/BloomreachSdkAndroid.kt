package com.bloomreach.sdk.maui.android

import android.content.Context
import anonymize
import clearLocalCustomerData
import com.bloomreach.sdk.maui.android.exception.BloomreachUnsupportedException
import com.bloomreach.sdk.maui.android.util.ForegroundActivityTracker
import com.bloomreach.sdk.maui.android.util.SerializeUtils.deserializeData
import com.bloomreach.sdk.maui.android.util.SerializeUtils.parseAsMap
import com.bloomreach.sdk.maui.android.util.SerializeUtils.parseBoolean
import com.bloomreach.sdk.maui.android.util.SerializeUtils.parseDouble
import com.bloomreach.sdk.maui.android.util.SerializeUtils.parseLong
import com.bloomreach.sdk.maui.android.util.SerializeUtils.serializeData
import com.bloomreach.sdk.maui.android.util.returnOnException
import com.exponea.sdk.Exponea
import com.exponea.sdk.util.Logger
import com.exponea.sdk.util.logOnException
import configure
import contentBlockCarouselSelectorResponse
import fetchAppInbox
import fetchAppInboxItem
import fetchConsents
import fetchRecommendation
import flushData
import getAppInboxButton
import getCheckPushSetup
import getCustomerCookie
import getDefaultProperties
import getFlushMode
import getFlushPeriod
import getInAppContentBlocksCarousel
import getInAppContentBlocksPlaceholder
import getLogLevel
import getSegments
import getSessionTimeout
import getTokenTrackFrequency
import identifyCustomer
import inAppContentBlocksAvailability
import inAppContentBlocksInvalidate
import inAppContentBlocksPrefetch
import isAutoPushNotification
import isAutomaticSessionTracking
import isConfigured
import markAppInboxAsRead
import registerLoggerCallback
import registerSegmentationDataCallback
import removeInAppMessageCallback
import removeSdkAuthErrorCallback
import setAppInboxProvider
import setAutomaticSessionTracking
import setCheckPushSetup
import setDefaultProperties
import setFlushMode
import setFlushPeriod
import setInAppMessageActionCallback
import setLogLevel
import setSdkAuthErrorCallback
import setSdkAuthToken
import setSessionTimeout
import stopIntegration
import trackAppInboxClick
import trackAppInboxClickWithoutTrackingConsent
import trackAppInboxOpened
import trackAppInboxOpenedWithoutTrackingConsent
import trackEvent
import trackInAppContentBlockClick
import trackInAppContentBlockClickWithoutTrackingConsent
import trackInAppContentBlockClose
import trackInAppContentBlockCloseWithoutTrackingConsent
import trackInAppContentBlockError
import trackInAppContentBlockErrorWithoutTrackingConsent
import trackInAppContentBlockShown
import trackInAppContentBlockShownWithoutTrackingConsent
import trackInAppMessageClick
import trackInAppMessageClickWithoutTrackingConsent
import trackInAppMessageClose
import trackInAppMessageCloseWithoutTrackingConsent
import trackPaymentEvent
import trackSessionEnd
import trackSessionStart
import unregisterLoggerCallback
import unregisterSegmentationDataCallback

class BloomreachSdkAndroid(private val context: Context) {

    init {
        ForegroundActivityTracker.register(context)
    }

    companion object {

        private var pendingOpenedPush: Map<String, Any>? = null
            set(value) {
                pushNotificationClickListener?.let { listener ->
                    value?.let { listener.invoke(it) }
                    field = null
                } ?: run {
                    field = value
                }
            }
        internal var pushNotificationClickListener: ((Map<String, Any>) -> Unit)? = null
            set(value) {
                field = value
                value?.let { newListener ->
                    pendingOpenedPush?.let { pendingData ->
                        newListener.invoke(pendingData)
                        pendingOpenedPush = null
                    }
                }
            }
        fun onPushNotificationClicked(
            action: String,
            actionName: String?,
            url: String?,
            additionalData: Map<String, Any?>?
        ) {
            val payload = mutableMapOf<String, Any>("actionType" to action)
            actionName?.let { payload["actionName"] = it }
            url?.let { payload["url"] = it }
            additionalData?.let { payload["attributes"] = it }
            // delivered immediately if a listener is set, otherwise kept until one is
            pendingOpenedPush = payload
        }
    }

    @Suppress("IMPLICIT_CAST_TO_ANY", "unused")
    fun invokeMethod(method: String?, params: String?): MethodResult = runCatching {
        val methodResult = when (method) {
            "Anonymize" -> this.anonymize(parseAsMap(params))
            "SetCheckPushSetup" -> this.setCheckPushSetup(parseBoolean(params))
            "GetCheckPushSetup" -> this.getCheckPushSetup()
            "Configure" -> this.configure(context, parseAsMap(params))
            "GetCustomerCookie" -> this.getCustomerCookie()
            "GetDefaultProperties" -> this.getDefaultProperties()
            "SetDefaultProperties" -> this.setDefaultProperties(parseAsMap(params))
            "GetFlushMode" -> this.getFlushMode()
            "SetFlushMode" -> this.setFlushMode(params!!)
            "GetFlushPeriod" -> this.getFlushPeriod()
            "SetFlushPeriod" -> this.setFlushPeriod(parseLong(params))
            "IdentifyCustomer" -> this.identifyCustomer(parseAsMap(params))
            "IsAutomaticSessionTracking" -> this.isAutomaticSessionTracking()
            "SetAutomaticSessionTracking" -> this.setAutomaticSessionTracking(parseBoolean(params))
            "IsAutoPushNotification" -> this.isAutoPushNotification()
            "IsConfigured" -> this.isConfigured()
            "ContentBlockCarouselSelectorResponse" -> this.contentBlockCarouselSelectorResponse(
                parseAsMap(params)
            )
            "RemoveInAppMessageCallback" -> this.removeInAppMessageCallback()
            "RemoveOpenedPushCallback" -> {
                pushNotificationClickListener = null
            }
            "RemoveReceivedPushCallback" -> {
                Exponea.notificationDataCallback = null
            }
            "SetAutoPushNotification" -> {
                Exponea.isAutoPushNotification = parseBoolean(params)
            }
            "SetCampaignTTL" -> {
                Exponea.campaignTTL = parseDouble(params)
            }
            "ClearLocalCustomerData" -> this.clearLocalCustomerData()
            "InAppContentBlocksInvalidate" -> this.inAppContentBlocksInvalidate(parseAsMap(params))
            "UnregisterSegmentationDataCallback" -> this.unregisterSegmentationDataCallback(params)
            "UnregisterLoggerCallback" -> this.unregisterLoggerCallback()
            "SetSdkAuthToken" -> this.setSdkAuthToken(params)
            "RemoveSdkAuthErrorCallback" -> this.removeSdkAuthErrorCallback()
            "GetLogLevel" -> this.getLogLevel()
            "SetLogLevel" -> this.setLogLevel(params!!)
            "GetSessionTimeout" -> this.getSessionTimeout()
            "SetSessionTimeout" -> this.setSessionTimeout(parseDouble(params))
            "GetTokenTrackFrequency" -> this.getTokenTrackFrequency()
            "TrackPaymentEvent" -> this.trackPaymentEvent(parseAsMap(params))
            "TrackEvent" -> this.trackEvent(parseAsMap(params))
            "TrackSessionEnd" -> this.trackSessionEnd()
            "TrackSessionStart" -> this.trackSessionStart()
            "HandleRemoteMessage" -> this.handleRemoteMessage(context, parseAsMap(params))
            "HandlePushNotificationOpened" -> this.handlePushNotificationOpened(parseAsMap(params))
            "HandlePushNotificationOpenedWithoutTrackingConsent" ->
                this.handlePushNotificationOpenedWithoutTrackingConsent(parseAsMap(params))
            "HandleCampaignClick" -> this.handleCampaignClick(context, params)
            "HandleHmsPushToken" -> this.handleHmsPushToken(context, params)
            "HandlePushToken" -> this.handlePushToken(context, params)
            "IsBloomreachNotification" -> this.isBloomreachNotification(parseAsMap(params))
            "TrackClickedPush" -> this.trackClickedPush(parseAsMap(params))
            "TrackClickedPushWithoutTrackingConsent" -> this.trackClickedPushWithoutTrackingConsent(
                parseAsMap(params)
            )
            "TrackPushToken" -> this.trackPushToken(params)
            "TrackDeliveredPush" -> this.trackDeliveredPush(parseAsMap(params))
            "TrackDeliveredPushWithoutTrackingConsent" ->
                this.trackDeliveredPushWithoutTrackingConsent(parseAsMap(params))
            "TrackHmsPushToken" -> this.trackHmsPushToken(params)
            "TrackInAppMessageClick" ->
                this.trackInAppMessageClick(deserializeData(params))
            "TrackInAppMessageClickWithoutTrackingConsent" ->
                this.trackInAppMessageClickWithoutTrackingConsent(deserializeData(params))
            "TrackInAppMessageClose" -> this.trackInAppMessageClose(deserializeData(params))
            "TrackInAppMessageCloseWithoutTrackingConsent" ->
                this.trackInAppMessageCloseWithoutTrackingConsent(deserializeData(params))
            "SetAppInboxProvider" ->
                this.setAppInboxProvider(parseAsMap(params))
            "TrackAppInboxClick" ->
                this.trackAppInboxClick(parseAsMap(params))
            "TrackAppInboxClickWithoutTrackingConsent" ->
                this.trackAppInboxClickWithoutTrackingConsent(parseAsMap(params))
            "TrackAppInboxOpened" ->
                this.trackAppInboxOpened(parseAsMap(params))
            "TrackAppInboxOpenedWithoutTrackingConsent" ->
                this.trackAppInboxOpenedWithoutTrackingConsent(parseAsMap(params))
            "TrackInAppContentBlockClick" ->
                this.trackInAppContentBlockClick(deserializeData(params))
            "TrackInAppContentBlockClickWithoutTrackingConsent" ->
                this.trackInAppContentBlockClickWithoutTrackingConsent(deserializeData(params))
            "TrackInAppContentBlockClose" ->
                this.trackInAppContentBlockClose(deserializeData(params))
            "TrackInAppContentBlockCloseWithoutTrackingConsent" ->
                this.trackInAppContentBlockCloseWithoutTrackingConsent(deserializeData(params))
            "TrackInAppContentBlockShown" ->
                this.trackInAppContentBlockShown(deserializeData(params))
            "TrackInAppContentBlockShownWithoutTrackingConsent" ->
                this.trackInAppContentBlockShownWithoutTrackingConsent(deserializeData(params))
            "TrackInAppContentBlockError" ->
                this.trackInAppContentBlockError(deserializeData(params))
            "TrackInAppContentBlockErrorWithoutTrackingConsent" ->
                this.trackInAppContentBlockErrorWithoutTrackingConsent(deserializeData(params))
            else -> {
                throw BloomreachUnsupportedException("Method $method is currently unsupported")
            }
        }
        return@runCatching MethodResult.success(serializeData(methodResult))
    }.returnOnException { t ->
        MethodResult.failure("Method $method failed: ${t.localizedMessage ?: t.javaClass.name}")
    }

    @Suppress("unused")
    fun invokeMethodAsync(method: String?, params: String?, done: (MethodResult) -> Unit) =
        runCatching {
            when (method) {
                "FlushData" -> this.flushData {
                    runCatching {
                        done(MethodResult(it, it.toString(), ""))
                    }.logOnException()
                }
                "SetReceivedPushCallback" -> this.setReceivedPushCallback {
                    runCatching {
                        val response = serializeData(it)
                        done(MethodResult.success(response))
                    }.logOnException()
                }
                "SetOpenedPushCallback" -> this.setOpenedPushCallback {
                    runCatching {
                        val response = serializeData(it)
                        done(MethodResult.success(response))
                    }.logOnException()
                }
                "RequestPushAuthorization" -> {
                    runCatching {
                        this.requestPushAuthorization(context) {
                            done(MethodResult(it, it.toString(), ""))
                        }
                    }.logOnException()
                }
                "SetInAppMessageActionCallback" ->
                    this.setInAppMessageActionCallback(parseAsMap(params)) { done(it) }
                "FetchAppInbox" ->
                    this.fetchAppInbox { done(it) }
                "FetchAppInboxItem" ->
                    this.fetchAppInboxItem(params) { done(it) }
                "MarkAppInboxAsRead" ->
                    this.markAppInboxAsRead(params) { done(it) }
                "FetchConsents" ->
                    this.fetchConsents { done(it) }
                "FetchRecommendation" ->
                    this.fetchRecommendation(parseAsMap(params)) { done(it) }
                "SetSdkAuthErrorCallback" ->
                    this.setSdkAuthErrorCallback { done(it) }
                "RegisterLoggerCallback" ->
                    this.registerLoggerCallback { done(it) }
                "InAppContentBlocksPrefetch" ->
                    this.inAppContentBlocksPrefetch(parseAsMap(params)) { done(it) }
                "InAppContentBlocksAvailability" ->
                    this.inAppContentBlocksAvailability(parseAsMap(params)) { done(it) }
                "GetSegments" ->
                    this.getSegments(parseAsMap(params)) { done(it) }
                "RegisterSegmentationDataCallback" ->
                    this.registerSegmentationDataCallback(parseAsMap(params)) { done(it) }
                "StopIntegration" -> this.stopIntegration {
                    runCatching {
                        done(MethodResult(it, it.toString(), ""))
                    }.logOnException()
                }
                else -> {
                    throw BloomreachUnsupportedException("Method $method is currently unsupported")
                }
            }
        }.onFailure { t ->
            Logger.e(this, "Method $method failed", t)
            runCatching {
                done(
                    MethodResult.failure(
                        "Method $method failed: ${t.localizedMessage ?: t.javaClass.name}"
                    )
                )
            }.logOnException()
        }

    @Suppress("unused")
    fun invokeMethodForUI(method: String?, params: String?): MethodResultForView = runCatching {
        val methodResult = when (method) {
            "GetAppInboxButton" -> this.getAppInboxButton(context)
            else -> {
                throw BloomreachUnsupportedException("Method $method is currently unsupported")
            }
        }
        return@runCatching methodResult
    }.returnOnException { t ->
        MethodResultForView.failure(
            "Method $method failed: ${t.localizedMessage ?: t.javaClass.name}"
        )
    }

    @Suppress("unused")
    fun invokeMethodAsyncForUI(
        method: String?,
        params: String?,
        callback: (MethodResult) -> Unit
    ): MethodResultForView = runCatching {
        val methodResult = when (method) {
            "GetInAppContentBlocksCarousel" -> {
                this.getInAppContentBlocksCarousel(parseAsMap(params), context) { updateData ->
                    runCatching {
                        callback(MethodResult.success(serializeData(updateData)))
                    }.logOnException()
                }
            }
            "GetInAppContentBlocksPlaceholder" -> {
                this.getInAppContentBlocksPlaceholder(parseAsMap(params), context) { updateData ->
                    runCatching {
                        callback(MethodResult.success(serializeData(updateData)))
                    }.logOnException()
                }
            }
            else -> {
                throw BloomreachUnsupportedException("Method $method is currently unsupported")
            }
        }
        return@runCatching methodResult
    }.returnOnException { t ->
        MethodResultForView.failure(
            "Method $method failed: ${t.localizedMessage ?: t.javaClass.name}"
        )
    }
}
