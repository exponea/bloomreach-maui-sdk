//
//  BloomreachInvokable.swift
//  BloomreachSDKMauiIOS
//
//  Created by Ankmara on 28.08.2023.
//

import ExponeaSDK
import Foundation
import UIKit
import UserNotifications

/// The native setter of automatic session tracking, which `ExponeaType` does not declare.
protocol AutomaticSessionTrackingSettable {
    func setAutomaticSessionTracking(automaticSessionTracking: Exponea.AutomaticSessionTracking)
}

extension ExponeaInternal: AutomaticSessionTrackingSettable {}

// How long and how often `flushData` retries while another flush is running, as in the React Native wrapper.
private let flushInProgressMaxWait: TimeInterval = 10
private let flushInProgressPollInterval: TimeInterval = 0.25

public protocol BloomreachInvokable {
    var exponeaSDK: ExponeaType { get set }
    func parse(method: String?, params: String?) -> MethodResult
    func parseAsync(method: String?, params: String?, done: @escaping (MethodResult) -> Void)
    func parseAsyncMethodForUI(method: String?, params: String?, done: @escaping (MethodResult) -> Void) -> MethodResultForUI

    // MARK: - Base
    func anonymize(data: [String: Any]) -> MethodResult
    func configure(data: [String: Any]) -> MethodResult
    func flushData(completion: TypeBlock<MethodResult>?)
    func getConfiguration() -> MethodResult
    func getCustomerCookie() -> MethodResult
    func getCheckPushSetup() -> MethodResult
    func getDefaultProperties() -> MethodResult
    func getFlushMode() -> MethodResult
    func getFlushPeriod() -> MethodResult
    func setFlushPeriod(millis: Int64?) -> MethodResult
    func getLogLevel() -> MethodResult
    func getSessionTimeout() -> MethodResult
    func setSessionTimeout(millis: Int64?) -> MethodResult
    func getTokenTrackFrequency() -> MethodResult
    func identifyCustomer(data: [String: Any]) -> MethodResult
    func isAutomaticSessionTracking() -> MethodResult
    func isAutoPushNotification() -> MethodResult
    func isConfigured() -> MethodResult
    func clearLocalCustomerData(appGroup: String?) -> MethodResult
    func stopIntegration(completion: TypeBlock<MethodResult>?)
    func getSegments(data: [String: Any], completion: TypeBlock<MethodResult>?)
    func registerSegmentationDataCallback(data: [String: Any], completion: TypeBlock<MethodResult>?)
    func unregisterSegmentationDataCallback(callbackId: String?) -> MethodResult
    func registerLoggerCallback(completion: TypeBlock<MethodResult>?)
    func unregisterLoggerCallback() -> MethodResult
    func setSdkAuthToken(token: String?) -> MethodResult
    func setSdkAuthErrorCallback(completion: TypeBlock<MethodResult>?)
    func removeSdkAuthErrorCallback() -> MethodResult
    func isSafeMode() -> MethodResult
    func setAutomaticSessionTracking(value: Bool) -> MethodResult
    func setCheckPushSetup(value: Bool) -> MethodResult
    func setDefaultProperties(data: [String: Any]) -> MethodResult
    func setFlushMode(value: String?) -> MethodResult
    func setLogLevel(level: String?) -> MethodResult
    func setSafeMode(value: Bool) -> MethodResult

    // MARK: - Tracking
    func trackPaymentEvent(data: [String: Any], timestamp: Double?) -> MethodResult
    func trackEvent(data: [String: Any], timestamp: Double?) -> MethodResult
    func trackSessionEnd() -> MethodResult
    func trackSessionStart() -> MethodResult

    // MARK: - Notification
    func handlePushNotificationOpened(data: [String: Any]) -> MethodResult
    func handlePushNotificationOpenedWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func handleCampaignIntent(url: String?) -> MethodResult
    func handleHmsPushToken() -> MethodResult
    func handlePushToken(token: String) -> MethodResult
    func isBloomreachNotification(userInfo: [String: Any]) -> MethodResult
    func trackClickedPush(data: [String: Any]) -> MethodResult
    func trackClickedPushWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackPushToken(token: String?) -> MethodResult
    func trackDeliveredPush(data: [String: Any]) -> MethodResult
    func trackDeliveredPushWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackHmsPushToken() -> MethodResult
    func setReceivedPushCallback(completion: TypeBlock<MethodResult>?)
    func setOpenedPushCallback(completion: TypeBlock<MethodResult>?)
    func requestPushAuthorization(completion: TypeBlock<MethodResult>?)

    // MARK: - InApp
    func setInAppMessageActionCallback(data: [String: Any], completion: TypeBlock<MethodResult>?)
    func trackInAppMessageClick(data: [String: Any]) -> MethodResult
    func trackInAppMessageClickWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackInAppMessageClose(data: [String: Any]) -> MethodResult
    func trackInAppMessageCloseWithoutTrackingConsent(data: [String: Any]) -> MethodResult

    // MARK: - AppInbox
    func fetchAppInbox(completion: TypeBlock<MethodResult>?)
    func fetchAppInboxItem(messageId: String?, completion: TypeBlock<MethodResult>?)
    func markAppInboxAsRead(messageId: String?, completion: TypeBlock<MethodResult>?)
    func setAppInboxProvider(data: [String: Any]) -> MethodResult
    func trackAppInboxClick(data: [String: Any]) -> MethodResult
    func trackAppInboxClickWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackAppInboxOpened(data: [String: Any]) -> MethodResult
    func trackAppInboxOpenedWithoutTrackingConsent(data: [String: Any]) -> MethodResult

    // MARK: - FetchAPI
    func fetchConsents(completion: TypeBlock<MethodResult>?)
    func fetchRecommendation(optionsData: [String: Any], completion: TypeBlock<MethodResult>?)

    // MARK: - InAppContentBlock
    func getInAppContentBlocksPlaceholder(params: [String: Any], actionUpdateCallback: @escaping TypeBlock<InAppContentBlockUpdateData>) -> MethodResultForUI
    func trackInAppContentBlockClick(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockClickWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockShown(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockShownWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockClose(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockCloseWithoutTrackingConsent(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockError(data: [String: Any]) -> MethodResult
    func trackInAppContentBlockErrorWithoutTrackingConsent(data: [String: Any]) -> MethodResult
}

public extension BloomreachInvokable {
    func parseAsyncMethodForUI(method: String?, params: String?, done: @escaping (MethodResult) -> Void) -> MethodResultForUI {
        switch BloomreachViewMethodType(method: method, params: params) {
        case let .fetchContentBlockCarousel(data):
            return getInAppContentBlocksCarousel(params: data) { update in
                guard let jsonData = try? JSONSerialization.data(withJSONObject: update, options: []),
                      let stringData = String(data: jsonData, encoding: .utf8) else {
                    done(.failure("Can't notify InAppContentBlockCarousel with native update"))
                    return
                }
                done(.success(stringData))
            }
        case .fetchStaticContentBlock:
            return getInAppContentBlocksPlaceholder(params: params.json) { updateData in
                guard let jsonData = try? JSONSerialization.data(withJSONObject: updateData.toMauiMap, options: []),
                      let stringData = String(data: jsonData, encoding: .utf8) else {
                    done(.failure("Can't notify InAppContentBlockPlaceholder with native update"))
                    return
                }
                done(.success(stringData))
            }
        case .unsupported:
            return .failure("Unsupported")
        }
    }

    func parseAsync(method: String?, params: String?, done: @escaping TypeBlock<MethodResult>) {
        switch BloomreachAsyncMethodType(method: method, params: params, asyncBlock: done) {
        case let .flushData(data):
            flushData(completion: data)
        case .unsupported:
            // always complete, otherwise the MAUI task never finishes
            done(.unsupportedMethod(method ?? "nil"))
        case let .setReceivedPushCallback(data):
            setReceivedPushCallback(completion: data)
        case let .setOpenedPushCallback(data):
            setOpenedPushCallback(completion: data)
        case let .requestPushAuthorization(data):
            requestPushAuthorization(completion: data)
        case let .setInAppMessageActionCallback(data, completion):
            setInAppMessageActionCallback(data: data, completion: completion)
        case .fetchAppInbox(completion: let completion):
            fetchAppInbox(completion: completion)
        case .fetchAppInboxItem(data: let data, completion: let completion):
            fetchAppInboxItem(messageId: data, completion: completion)
        case .markAppInboxAsRead(data: let data, completion: let completion):
            markAppInboxAsRead(messageId: data, completion: completion)
        case .fetchConsents(completion: let completion):
            fetchConsents(completion: completion)
        case .fetchRecommendation(data: let data, completion: let completion):
            fetchRecommendation(optionsData: data, completion: completion)
        case .stopIntegration(completion: let completion):
            stopIntegration(completion: completion)
        case let .inAppContentBlocksPrefetch(data, completion):
            inAppContentBlocksPrefetch(data: data, completion: completion)
        case let .inAppContentBlocksAvailability(data, completion):
            inAppContentBlocksAvailability(data: data, completion: completion)
        case let .setSdkAuthErrorCallback(completion):
            setSdkAuthErrorCallback(completion: completion)
        case let .registerLoggerCallback(completion):
            registerLoggerCallback(completion: completion)
        case let .getSegments(data, completion):
            getSegments(data: data, completion: completion)
        case let .registerSegmentationDataCallback(data, completion):
            registerSegmentationDataCallback(data: data, completion: completion)
        }
    }

    func parse(method: String?, params: String?) -> MethodResult {
        switch BloomreachMethodType(method: method, params: params) {
        case let .anonymize(data):
            return anonymize(data: data)
        case .getCustomerCookie:
            return getCustomerCookie()
        case .unsupported:
            return MethodResult.unsupportedMethod(method ?? "nil")
        case let .configure(data):
            return configure(data: data)
        case .getConfiguration:
            return getConfiguration()
        case .getCheckPushSetup:
            return getCheckPushSetup()
        case .getDefaultProperties:
            return getDefaultProperties()
        case .getFlushMode:
            return getFlushMode()
        case .getFlushPeriod:
            return getFlushPeriod()
        case let .setFlushPeriod(data):
            return setFlushPeriod(millis: data)
        case .getLogLevel:
            return getLogLevel()
        case .getSessionTimeout:
            return getSessionTimeout()
        case let .setSessionTimeout(data):
            return setSessionTimeout(millis: data)
        case .getTokenTrackFrequency:
            return getTokenTrackFrequency()
        case let .identifyCustomer(data):
            return identifyCustomer(data: data)
        case .isAutomaticSessionTracking:
            return isAutomaticSessionTracking()
        case .isAutoPushNotification:
            return isAutoPushNotification()
        case .isConfigured:
            return isConfigured()
        case let .inAppContentBlocksInvalidate(data):
            return inAppContentBlocksInvalidate(data: data)
        case let .setSdkAuthToken(token):
            return setSdkAuthToken(token: token)
        case .removeSdkAuthErrorCallback:
            return removeSdkAuthErrorCallback()
        case let .contentBlockCarouselSelectorResponse(data):
            return contentBlockCarouselSelectorResponse(data: data)
        case .removeInAppMessageCallback:
            // back to the SDK defaults: SDK handles actions and tracks them
            exponeaSDK.inAppMessagesDelegate = InAppMessageActionDelegateObject(
                overrideDefaultBehavior: false, trackActions: true, completion: nil
            )
            return .success(nil)
        case .removeOpenedPushCallback:
            MauiPushNotificationDelegate.shared.setOpenedCompletion(nil)
            return .success(nil)
        case .removeReceivedPushCallback:
            MauiPushNotificationDelegate.shared.setReceivedCompletion(nil)
            return .success(nil)
        case .setAutoPushNotification, .setCampaignTTL:
            // Android-only runtime options; iOS sets them at configure time
            Exponea.logger.log(.warning, message: "\(method ?? "") is not supported on iOS, ignoring")
            return .success(nil)
        case .unregisterLoggerCallback:
            return unregisterLoggerCallback()
        case let .unregisterSegmentationDataCallback(callbackId):
            return unregisterSegmentationDataCallback(callbackId: callbackId)
        case let .clearLocalCustomerData(appGroup):
            return clearLocalCustomerData(appGroup: appGroup)
        case .isSafeMode:
            return isSafeMode()
        case let .setAutomaticSessionTracking(data):
            return setAutomaticSessionTracking(value: data)
        case let .setCheckPushSetup(data):
            return setCheckPushSetup(value: data)
        case let .setDefaultProperties(data):
            return setDefaultProperties(data: data)
        case let .setFlushMode(data):
            return setFlushMode(value: data)
        case let .setLogLevel(data):
            return setLogLevel(level: data)
        case let .setSafeMode(data):
            return setSafeMode(value: data)
        case let .trackPaymentEvent(data):
            return trackPaymentEvent(data: data["payment"] as! [String: Any], timestamp: .assertValueFromDict(data: data, key: "timestamp"))
        case let .trackEvent(data):
            return trackEvent(data: data["event"] as! [String: Any], timestamp: .assertValueFromDict(data: data, key: "timestamp"))
        case .trackSessionEnd:
            return trackSessionEnd()
        case .trackSessionStart:
            return trackSessionStart()
        case let .handlePushNotificationOpened(data):
            return handlePushNotificationOpened(data: data)
        case let .handlePushNotificationOpenedWithoutTrackingConsent(data):
            return handlePushNotificationOpenedWithoutTrackingConsent(data: data)
        case let .handleCampaignIntent(data):
            return handleCampaignIntent(url: data)
        case .handleHmsPushToken:
            return handleHmsPushToken()
        case let .handlePushToken(data):
            return handlePushToken(token: data ?? "")
        case let .isBloomreachNotification(data):
            return isBloomreachNotification(userInfo: data)
        case let .trackClickedPush(data):
            return trackClickedPush(data: data)
        case let .trackClickedPushWithoutTrackingConsent(data):
            return trackClickedPushWithoutTrackingConsent(data: data)
        case let .trackPushToken(data):
            return trackPushToken(token: data)
        case let .trackDeliveredPush(data):
            return trackDeliveredPush(data: data)
        case let .trackDeliveredPushWithoutTrackingConsent(data):
            return trackDeliveredPushWithoutTrackingConsent(data: data)
        case .trackHmsPushToken:
            return trackHmsPushToken()
        case .handleRemoteMessageTimeWillExpire:
            return handleRemoteMessageTimeWillExpire()
        case let .trackInAppMessageClick(data):
            return trackInAppMessageClick(data: data)
        case let .trackInAppMessageClickWithoutTrackingConsent(data):
            return trackInAppMessageClickWithoutTrackingConsent(data: data)
        case let .trackInAppMessageClose(data):
            return trackInAppMessageClose(data: data)
        case let .trackInAppMessageCloseWithoutTrackingConsent(data):
            return trackInAppMessageCloseWithoutTrackingConsent(data: data)
        case let .setAppInboxProvider(data):
            return setAppInboxProvider(data: data)
        case let .trackAppInboxClick(data):
            return trackAppInboxClick(data: data)
        case let .trackAppInboxClickWithoutTrackingConsent(data):
            return trackAppInboxClickWithoutTrackingConsent(data: data)
        case let .trackAppInboxOpened(data):
            return trackAppInboxOpened(data: data)
        case let .trackAppInboxOpenedWithoutTrackingConsent(data):
            return trackAppInboxOpenedWithoutTrackingConsent(data: data)
        case .trackInAppContentBlockClick(data: let data):
            return trackInAppContentBlockClick(data: data)
        case .trackInAppContentBlockClickWithoutTrackingConsent(data: let data):
            return trackInAppContentBlockClickWithoutTrackingConsent(data: data)
        case .trackInAppContentBlockShown(data: let data):
            return trackInAppContentBlockShown(data: data)
        case .trackInAppContentBlockShownWithoutTrackingConsent(data: let data):
            return trackInAppContentBlockShownWithoutTrackingConsent(data: data)
        case .trackInAppContentBlockClose(data: let data):
            return trackInAppContentBlockClose(data: data)
        case .trackInAppContentBlockCloseWithoutTrackingConsent(data: let data):
            return trackInAppContentBlockCloseWithoutTrackingConsent(data: data)
        case .trackInAppContentBlockError(data: let data):
            return trackInAppContentBlockError(data: data)
        case .trackInAppContentBlockErrorWithoutTrackingConsent(data: let data):
            return trackInAppContentBlockErrorWithoutTrackingConsent(data: data)
        }
    }
}

// MARK: - Base
public extension BloomreachInvokable {
    func anonymize(data: [String: Any]) -> MethodResult {
        do {
            // Integrations given without a base URL use the SDK default, as in the native SDKs.
            let defaultBaseUrl = Constants.Repository.baseUrl
            let mappingDic = data["projectMapping"] as? [String: Any]
            // 1. Resolve the integration to switch to: a stream, a project, or the current main project
            //    when only a route map is given.
            let integration: (any ExponeaIntegrationType)?
            if let streamDic = data["stream"] as? [String: Any] {
                guard let streamId = streamDic["streamId"] as? String, !streamId.isEmpty else {
                    throw BloomreachError.missingProperty(key: "stream.streamId")
                }
                integration = ExponeaIntegration(baseUrl: streamDic["baseUrl"] as? String ?? defaultBaseUrl, streamId: streamId)
            } else if let projectDic = data["project"] as? [String: Any] {
                integration = try parseExponeaProject(projectDic, defaultBaseUrl: defaultBaseUrl)
            } else if mappingDic != nil {
                guard let current = exponeaSDK.configuration?.mainProject else {
                    throw BloomreachError.missingProperty(key: "project")
                }
                integration = current
            } else {
                integration = nil
            }
            // 2. Route maps only apply to projects; nil clears existing overrides.
            var mappings: [EventType: [ExponeaProject]]?
            if integration is ExponeaProject, let mappingDic {
                mappings = try parseProjectMappings(mappingDic, defaultBaseUrl: defaultBaseUrl)
            } else if integration is ExponeaIntegration, mappingDic?.isEmpty == false {
                Exponea.logger.log(.warning, message: "Project mapping is ignored when anonymizing into an event stream")
            }
            if let integration {
                exponeaSDK.anonymize(exponeaIntegrationType: integration, exponeaProjectMapping: mappings)
            } else {
                exponeaSDK.anonymize()
            }
            return MethodResult.success("Anonymized")
        } catch {
            return .failure("Anonymize error: \(error.localizedDescription)")
        }
    }

    private func parseExponeaProject(_ source: [String: Any], defaultBaseUrl: String) throws -> ExponeaProject {
        guard let projectToken = source["projectToken"] as? String else {
            throw BloomreachError.missingProperty(key: "projectToken")
        }
        guard let authorizationString = source["authorization"] as? String else {
            throw BloomreachError.missingProperty(key: "authorization")
        }
        let baseUrl = source["baseUrl"] as? String ?? defaultBaseUrl
        return ExponeaProject(baseUrl: baseUrl, projectToken: projectToken, authorization: .token(authorizationString))
    }

    private func parseProjectMappings(_ source: [String: Any], defaultBaseUrl: String) throws -> [EventType: [ExponeaProject]] {
        var mapping: [EventType: [ExponeaProject]]  = [:]
        for (key, value) in source {
            let eventType: EventType
            switch key {
            case "install":
                eventType = EventType.install
            case "session_start":
                eventType = EventType.sessionStart
            case "session_end":
                eventType = EventType.sessionEnd
            case "track_event":
                eventType = EventType.customEvent
            case "track_customer":
                eventType = EventType.identifyCustomer
            case "payment":
                eventType = EventType.payment
            case "push_token":
                eventType = EventType.registerPushToken
            case "push_delivered":
                eventType = EventType.pushDelivered
            case "push_opened":
                eventType = EventType.pushOpened
            case "campaign_click":
                eventType = EventType.campaignClick
            case "banner":
                eventType = EventType.banner
            default:
                throw BloomreachError.invalidValue(key: "EventType", value: key)
            }
            guard let projectArray = value as? [Any] else {
                throw BloomreachError.invalidValue(key: key, value: String(describing: value))
            }
            mapping[eventType] = try projectArray.map { item in
                guard let projectDic = item as? [String: Any] else {
                    throw BloomreachError.invalidValue(key: key, value: String(describing: item))
                }
                return try parseExponeaProject(projectDic, defaultBaseUrl: defaultBaseUrl)
            }
        }
        return mapping
    }

    func configure(data: [String: Any]) -> MethodResult {
        guard !exponeaSDK.isConfigured else {
            return .failure("SDK is already configured")
        }
        do {
            let configuration = try Configuration(data: data)
            let defaultProperties = configuration.defaultProperties.map { JsonDataParser.parse(dictionary: $0) }
            let sdkConfiguration: ExponeaSDK.Configuration
            // The app calls handlePushNotificationOpened/handlePushNotificationToken from its AppDelegate;
            // native swizzling would track every push open a second time on top of those calls.
            let automaticPushNotificationTracking = false
            if let streamId = configuration.streamId {
                // Event streams (Data Hub): authorized per customer with SDK auth tokens (JWT), no project token.
                sdkConfiguration = try .init(
                    integrationConfig: Exponea.StreamSettings(
                        streamId: streamId,
                        baseUrl: configuration.baseUrl
                    ),
                    appGroup: configuration.appGroup,
                    defaultProperties: defaultProperties,
                    inAppContentBlocksPlaceholders: configuration.inAppContentBlocksPlaceholders,
                    sessionTimeout: configuration.sessionTimeout,
                    automaticSessionTracking: configuration.automaticSessionTracking,
                    automaticPushNotificationTracking: automaticPushNotificationTracking,
                    requirePushAuthorization: configuration.requirePushAuthorization,
                    tokenTrackFrequency: configuration.tokenTrackFrequency,
                    flushEventMaxRetries: configuration.flushEventMaxRetries,
                    allowDefaultCustomerProperties: configuration.allowDefaultCustomerProperties,
                    advancedAuthEnabled: nil,
                    manualSessionAutoClose: configuration.manualSessionAutoClose,
                    applicationID: configuration.applicationID,
                    regenerateDeviceIdOnAnonymize: configuration.regenerateDeviceIdOnAnonymize
                )
            } else {
                guard let projectToken = configuration.projectToken, !projectToken.isEmpty else {
                    throw BloomreachError.missingProperty(key: "projectToken")
                }
                guard let token = configuration.token, !token.isEmpty else {
                    throw BloomreachError.missingProperty(key: "authorization")
                }
                let baseUrl = configuration.baseUrl ?? Constants.Repository.baseUrl
                sdkConfiguration = try .init(
                    projectToken: projectToken,
                    projectMapping: try configuration.projectRouteMap.map {
                        try parseProjectMappings($0, defaultBaseUrl: baseUrl)
                    },
                    authorization: .token(token),
                    baseUrl: baseUrl,
                    appGroup: configuration.appGroup,
                    defaultProperties: defaultProperties,
                    inAppContentBlocksPlaceholders: configuration.inAppContentBlocksPlaceholders,
                    sessionTimeout: configuration.sessionTimeout,
                    automaticSessionTracking: configuration.automaticSessionTracking,
                    automaticPushNotificationTracking: automaticPushNotificationTracking,
                    requirePushAuthorization: configuration.requirePushAuthorization,
                    tokenTrackFrequency: configuration.tokenTrackFrequency,
                    flushEventMaxRetries: configuration.flushEventMaxRetries,
                    allowDefaultCustomerProperties: configuration.allowDefaultCustomerProperties,
                    advancedAuthEnabled: configuration.advancedAuthEnabled,
                    manualSessionAutoClose: configuration.manualSessionAutoClose,
                    applicationID: configuration.applicationID,
                    regenerateDeviceIdOnAnonymize: configuration.regenerateDeviceIdOnAnonymize
                )
            }
            let authContext = (data["customerIdentity"] as? [String: Any]).map {
                CustomerIdentity(
                    customerIds: $0["customerIds"] as? [String: String] ?? [:],
                    jwtToken: $0["sdkAuthToken"] as? String
                )
            }
            exponeaSDK.configure(with: sdkConfiguration, authContext: authContext)
            guard exponeaSDK.isConfigured else {
                return .failure("SDK failed to initialize, see native logs for details")
            }
            // the native SDK holds the delegate weakly; the shared instance keeps it alive
            exponeaSDK.pushNotificationsDelegate = MauiPushNotificationDelegate.shared
            return .success("Configuration done")
        } catch let error {
            return .failure("Configuration error: \(error.localizedDescription)")
        }
    }

    func flushData(completion: TypeBlock<MethodResult>?) {
        flushData(maxWait: flushInProgressMaxWait, pollInterval: flushInProgressPollInterval, completion: completion)
    }

    /// Waits up to `maxWait` for a flush that is already running (another call, or the SDK's own flush after an event
    /// in immediate mode) instead of failing at once; the native Android SDK queues the caller behind the running flush.
    /// `now` is the clock and `retryAfter` the way a retry waits; tests replace both to run the retries without waiting.
    internal func flushData(
        maxWait: TimeInterval,
        pollInterval: TimeInterval,
        now: @escaping () -> Date = { Date() },
        retryAfter: @escaping (TimeInterval, @escaping () -> Void) -> Void = { delay, retry in
            DispatchQueue.global(qos: .utility).asyncAfter(deadline: .now() + delay, execute: retry)
        },
        completion: TypeBlock<MethodResult>?
    ) {
        // Retries stay on the SDK instance the call started with, even if another one is set up in the meantime.
        let sdk = exponeaSDK
        let deadline = now().addingTimeInterval(maxWait)
        func attempt() {
            sdk.flushData { result in
                switch result {
                case .success:
                    completion?(.success("true"))
                case .flushAlreadyInProgress:
                    guard now() < deadline else {
                        completion?(.failure("Flush already in progress"))
                        return
                    }
                    retryAfter(pollInterval, attempt)
                case .noInternetConnection:
                    completion?(.failure("No internet connection"))
                case let .error(error):
                    completion?(.failure("Flush error \(error.localizedDescription)"))
                @unknown default:
                    completion?(.failure("Flush ended with an unknown result"))
                }
            }
        }
        attempt()
    }

    func getConfiguration() -> MethodResult {
        guard let conf = exponeaSDK.configuration, let data = try? JSONEncoder().encode(conf) else {
            return .failure("Cant read configuration")
        }
        return .success(data.base64EncodedString())
    }

    func getCustomerCookie() -> MethodResult {
        if let customerCookie = exponeaSDK.customerCookie {
            return .success(customerCookie)
        }
        return .failure("customerCookie is nil")
    }

    func getCheckPushSetup() -> MethodResult {
        .success(exponeaSDK.checkPushSetup ? "true" : "false")
    }

    func getDefaultProperties() -> MethodResult {
        guard let properties = exponeaSDK.defaultProperties,
              let jsonProps = try? JSONSerialization.data(withJSONObject: properties, options: []),
              let stringProps = String(data: jsonProps, encoding: .utf8) else {
            return .failure("Cant get properties")
        }
        return .success(stringProps)
    }

    func getFlushMode() -> MethodResult {
        let flushMode: String
        switch exponeaSDK.flushingMode {
        case .automatic:
            flushMode = "app_close"
        case .immediate:
            flushMode = "immediate"
        case .manual:
            flushMode = "manual"
        case .periodic:
            flushMode = "period"
        @unknown default:
            return .failure("Unknown flush mode")
        }
        return .success(flushMode)
    }

    func getFlushPeriod() -> MethodResult {
        let period: String
        switch exponeaSDK.flushingMode {
        case let .periodic(value):
            period = "\(value * 1000)"
        default:
            return .failure("Unknown flush period")
        }
        return .success(period)
    }

    func setFlushPeriod(millis: Int64?) -> MethodResult {
        guard let millis = millis else {
            return .failure("Flush period not set")
        }
        exponeaSDK.flushingMode = .periodic(Int(exactly: millis / 1000) ?? 0)
        return .success("Flush period set successfuly")
    }

    func getTokenTrackFrequency() -> MethodResult {
        guard let configuration = exponeaSDK.configuration else {
            return .failure("Token track frequency is unknown")
        }
        let tokenFrequencyString: String
        switch configuration.tokenTrackFrequency {
        case .daily:
            tokenFrequencyString = "daily"
        case .everyLaunch:
            tokenFrequencyString = "every_launch"
        case .onTokenChange:
            tokenFrequencyString = "on_token_change"
        @unknown default:
            return .failure("Unknown token track frequency")
        }
        return .success(tokenFrequencyString)
    }

    func getSessionTimeout() -> MethodResult {
        guard let conf = exponeaSDK.configuration else {
            return .failure("Session timeout is unknown")
        }
        return .success("\(Int(conf.sessionTimeout * 1000))")
    }

    func setSessionTimeout(millis: Int64?) -> MethodResult {
        guard let millis = millis else {
            return .failure("Flush period not set")
        }
        guard let sessionTracking = exponeaSDK as? AutomaticSessionTrackingSettable else {
            return .failure("Session timeout can't be set")
        }
        sessionTracking.setAutomaticSessionTracking(automaticSessionTracking: .enabled(timeout: Double(millis) / 1000))
        return .success("Flush period set successfuly")
    }

    func getLogLevel() -> MethodResult {
        let logLevelString: String
        switch Exponea.logger.logLevel {
        case .error:
            logLevelString = "error"
        case .verbose:
            logLevelString = "verbose"
        case .none:
            logLevelString = "off"
        case .warning:
            logLevelString = "warn"
        @unknown default:
            return .failure("Unknown log level")
        }
        return .success(logLevelString)
    }

    @discardableResult
    func identifyCustomer(data: [String: Any]) -> MethodResult {
        let customer: Customer = .init(data: data)
        if let token = customer.sdkAuthToken {
            exponeaSDK.identifyCustomer(
                context: CustomerIdentity(customerIds: customer.customerIds ?? [:], jwtToken: token),
                properties: customer.properties,
                timestamp: customer.timestamp
            )
        } else {
            exponeaSDK.identifyCustomer(
                customerIds: customer.customerIds,
                properties: customer.properties,
                timestamp: customer.timestamp
            )
        }
        return .success("Identify customer done")
    }

    func isAutomaticSessionTracking() -> MethodResult {
        .success(exponeaSDK.configuration?.automaticSessionTracking == true ? "true" : "false")
    }

    func isAutoPushNotification() -> MethodResult {
        .success(exponeaSDK.configuration?.automaticPushNotificationTracking == true ? "true" : "false")
    }

    func clearLocalCustomerData(appGroup: String?) -> MethodResult {
        guard !exponeaSDK.isConfigured else {
            return .failure("ClearLocalCustomerData is unavailable while the SDK integration is running; call StopIntegration first")
        }
        guard let appGroup, !appGroup.isEmpty else {
            return .failure("appGroup is required for ClearLocalCustomerData on iOS")
        }
        exponeaSDK.clearLocalCustomerData(appGroup: appGroup)
        return .success(nil)
    }

    func stopIntegration(completion: TypeBlock<MethodResult>?) {
        guard exponeaSDK.isConfigured else {
            // Native SDK does not call back when not configured; report failure instead of hanging.
            completion?(MethodResult(success: false, data: "false", error: "SDK is not configured"))
            return
        }
        exponeaSDK.stopIntegration {
            SegmentationRegistry.shared.releaseAll()
            completion?(.success("true"))
        }
    }

    func getSegments(data: [String: Any], completion: TypeBlock<MethodResult>?) {
        guard exponeaSDK.isConfigured else {
            completion?(.failure("SDK is not configured"))
            return
        }
        guard let category = data["exposingCategory"] as? String else {
            completion?(.missingProperty("exposingCategory"))
            return
        }
        let force = data["force"] as? Bool ?? false
        exponeaSDK.getSegments(force: force, category: SegmentCategory(type: category, data: [])) { segments in
            completion?(.success(segments.toMauiList.jsonData))
        }
    }

    func registerSegmentationDataCallback(data: [String: Any], completion: TypeBlock<MethodResult>?) {
        guard let callbackId = data["callbackId"] as? String else {
            completion?(.missingProperty("callbackId"))
            return
        }
        guard let category = data["exposingCategory"] as? String else {
            completion?(.missingProperty("exposingCategory"))
            return
        }
        SegmentationRegistry.shared.register(
            callbackId: callbackId,
            category: category,
            includeFirstLoad: data["includeFirstLoad"] as? Bool ?? false
        ) { segments in
            completion?(.success(segments.jsonData))
        }
    }

    func setSdkAuthToken(token: String?) -> MethodResult {
        guard let token, !token.isEmpty else {
            return .missingProperty("token")
        }
        exponeaSDK.setSdkAuthToken(token)
        return .success(nil)
    }

    /// Forwards SDK auth (JWT) errors to .NET so the app can supply a new token with SetSdkAuthToken.
    /// Error codes match the Android SDK.
    func setSdkAuthErrorCallback(completion: TypeBlock<MethodResult>?) {
        exponeaSDK.setJwtErrorHandler { context in
            let errorCode: String
            switch context.reason {
            case .notProvided: errorCode = "TOKEN_NOT_PROVIDED"
            case .invalid: errorCode = "TOKEN_REJECTED"
            case .expired: errorCode = "TOKEN_EXPIRED"
            case .expiredSoon: errorCode = "TOKEN_ABOUT_TO_EXPIRE"
            case .insufficient: errorCode = "TOKEN_INSUFFICIENT"
            @unknown default: errorCode = "TOKEN_REJECTED"
            }
            let payload: [String: Any] = ["errorCode": errorCode, "customerIds": context.customerIds ?? [:]]
            completion?(.success(payload.jsonData))
        }
    }

    func removeSdkAuthErrorCallback() -> MethodResult {
        exponeaSDK.setJwtErrorHandler { _ in }
        return .success(nil)
    }

    func registerLoggerCallback(completion: TypeBlock<MethodResult>?) {
        LoggerBridge.shared.register { entry in
            completion?(.success(entry.jsonData))
        }
    }

    func unregisterLoggerCallback() -> MethodResult {
        LoggerBridge.shared.unregister()
        return .success(nil)
    }

    func unregisterSegmentationDataCallback(callbackId: String?) -> MethodResult {
        guard let callbackId else {
            return .missingProperty("callbackId")
        }
        SegmentationRegistry.shared.unregister(callbackId: callbackId)
        return .success(nil)
    }

    func isConfigured() -> MethodResult {
        .success(exponeaSDK.isConfigured ? "true" : "false")
    }

    func isSafeMode() -> MethodResult {
        .success(exponeaSDK.safeModeEnabled ? "true" : "false")
    }

    func setAutomaticSessionTracking(value: Bool) -> MethodResult {
        guard let sessionTracking = exponeaSDK as? AutomaticSessionTrackingSettable else {
            return .failure("Automatic session tracking can't be set")
        }
        // keep the configured session timeout instead of resetting it to the default
        let timeout = exponeaSDK.configuration?.sessionTimeout ?? Constants.Session.defaultTimeout
        sessionTracking.setAutomaticSessionTracking(automaticSessionTracking: value ? .enabled(timeout: timeout) : .disabled)
        return .success("Automatic session set")
    }

    func setCheckPushSetup(value: Bool) -> MethodResult {
        exponeaSDK.checkPushSetup = value
        return .success("CheckPush has been set to \(value)")
    }

    func setDefaultProperties(data: [String: Any]) -> MethodResult {
        exponeaSDK.defaultProperties = JsonDataParser.parse(dictionary: data)
        return .success("Default properties set")
    }

    func setFlushMode(value: String?) -> MethodResult {
        guard let value = value else {
            return .failure("Cant set flush mode")
        }
        switch true {
        case value.contains("app_close"):
            exponeaSDK.flushingMode = .automatic
        case value.contains("immediate"):
            exponeaSDK.flushingMode = .immediate
        case value.contains("manual"):
            exponeaSDK.flushingMode = .manual
        case value.contains("period"):
            // default flush period = 5 min
            exponeaSDK.flushingMode = .periodic(5 * 60)
        default:
            assertionFailure()
            return .failure("Cant set flush mode")
        }
        return .success("Flush mode has been set")
    }

    func setLogLevel(level: String?) -> MethodResult {
        guard let level = level else {
            return .failure("Log level has not been set")
        }
        switch level {
        case "unknown", "off":
            Exponea.logger.logLevel = .none
        case "error":
            Exponea.logger.logLevel = .error
        case "warning":
            Exponea.logger.logLevel = .warning
        case "info", "debug", "verbose":
            Exponea.logger.logLevel = .verbose
        default:
            return .failure("Log level has not been set")
        }
        return .success("Log level has been set")
    }

    func setSafeMode(value: Bool) -> MethodResult {
        exponeaSDK.safeModeEnabled = value
        return .success("Safe mode has been set to \(value)")
    }
}

// MARK: - Tracking
public extension BloomreachInvokable {
    func trackPaymentEvent(data: [String: Any], timestamp: Double?) -> MethodResult {
        exponeaSDK.trackPayment(properties: JsonDataParser.parse(dictionary: data), timestamp: timestamp)
        return .success(nil)
    }

    func trackEvent(
        data: [String: Any],
        timestamp: Double?
    ) -> MethodResult {
        guard let attrsAny = data["attributes"] as? [String: Any] else {
            return .failure("Unable to parse Event properties")
        }
        exponeaSDK.trackEvent(
            properties: JsonDataParser.parse(dictionary: attrsAny),
            timestamp: timestamp,
            eventType: .assertValueFromDict(data: data, key: "name")
        )
        return .success(nil)
    }

    func trackSessionEnd() -> MethodResult {
        exponeaSDK.trackSessionEnd()
        return .success(nil)
    }

    func trackSessionStart() -> MethodResult {
        exponeaSDK.trackSessionStart()
        return .success(nil)
    }
}

// MARK: - Notification
public extension BloomreachInvokable {
    func handlePushNotificationOpened(data: [String: Any]) -> MethodResult {
        guard let userInfo = data["attributes"] as? [String: Any] else {
            return .failure("Push notification payload is missing")
        }
        let identifier = data["url"] as? String
        exponeaSDK.handlePushNotificationOpened(userInfo: userInfo, actionIdentifier: identifier)
        return .success(nil)
    }

    func handlePushNotificationOpenedWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        guard let userInfo = data["attributes"] as? [String: Any] else {
            return .failure("Push notification payload is missing")
        }
        let identifier = data["url"] as? String
        exponeaSDK.handlePushNotificationOpenedWithoutTrackingConsent(userInfo: userInfo, actionIdentifier: identifier)
        return .success(nil)
    }

    func handleCampaignIntent(url: String?) -> MethodResult {
        guard let url = URL(string: url ?? "") else {
            return .failure("Incorrect URL")
        }
        exponeaSDK.trackCampaignClick(url: url, timestamp: Date().timeIntervalSince1970)
        return .success(nil)
    }

    func handleHmsPushToken() -> MethodResult {
        .unsupportedMethod("unsupported method")
    }

    func handlePushToken(token: String) -> MethodResult {
        exponeaSDK.handlePushNotificationToken(token: token)
        return .success(nil)
    }

    func isBloomreachNotification(userInfo: [String: Any]) -> MethodResult {
        let isExponea = Exponea.isExponeaNotification(userInfo: userInfo)
        return .success(isExponea ? "true" : "false")
    }

    func handleRemoteMessageTimeWillExpire() -> MethodResult {
        guard let notifService = BloomreachSdkIOS.instance.notificationService else {
            return .failure("No previous Push notification handling")
        }
        notifService.serviceExtensionTimeWillExpire()
        BloomreachSdkIOS.instance.notificationService = nil
        return .success("true")
    }

    func trackClickedPush(data: [String: Any]) -> MethodResult {
        exponeaSDK.trackPushOpened(with: data)
        return .success(nil)
    }

    func trackClickedPushWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        exponeaSDK.trackPushOpenedWithoutTrackingConsent(with: data)
        return .success(nil)
    }

    func trackPushToken(token: String?) -> MethodResult {
        guard let token else {
            // the native SDK would only log an error for a nil token
            return .failure("Push token is missing")
        }
        exponeaSDK.trackPushToken(token)
        return .success(nil)
    }

    func trackDeliveredPush(data: [String: Any]) -> MethodResult {
        exponeaSDK.trackPushReceived(userInfo: data)
        return .success(nil)
    }

    func trackDeliveredPushWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        exponeaSDK.trackPushReceivedWithoutTrackingConsent(userInfo: data)
        return .success(nil)
    }

    func trackHmsPushToken() -> MethodResult {
        .unsupportedMethod("unsupported method")
    }

    func setOpenedPushCallback(completion: TypeBlock<MethodResult>?) {
        MauiPushNotificationDelegate.shared.setOpenedCompletion(completion)
        exponeaSDK.pushNotificationsDelegate = MauiPushNotificationDelegate.shared
    }

    func setReceivedPushCallback(completion: TypeBlock<MethodResult>?) {
        MauiPushNotificationDelegate.shared.setReceivedCompletion(completion)
        exponeaSDK.pushNotificationsDelegate = MauiPushNotificationDelegate.shared
    }

    func requestPushAuthorization(completion: TypeBlock<MethodResult>?) {
        UNUserNotificationCenter.current().requestAuthorization(options: [.badge, .alert, .sound]) { (granted, error) in
            if let error {
                completion?(.failure(error.localizedDescription))
            } else if granted {
                DispatchQueue.main.async {
                    UIApplication.shared.registerForRemoteNotifications()
                }
                completion?(.success("true"))
            } else {
                completion?(.success("false"))
            }
        }
    }
}

// MARK: - InApp
public extension BloomreachInvokable {
    func setInAppMessageActionCallback(data: [String: Any], completion: TypeBlock<MethodResult>?) {
        exponeaSDK.inAppMessagesDelegate = InAppMessageActionDelegateObject(
            overrideDefaultBehavior: data["overrideDefaultBehavior"] as? Bool ?? false,
            trackActions: data["trackActions"] as? Bool ?? true,
            completion: completion
        )
    }

    func trackInAppMessageClick(data: [String: Any]) -> MethodResult {
        guard let messageData = data["message"] as? String else {
            return .failure("InApp message data are invalid")
        }
        exponeaSDK.trackInAppMessageClick(
            message: .init(
                mauiDataMap: messageData.json
            ),
            buttonText: data["buttonText"] as? String,
            buttonLink: data["buttonLink"] as? String
        )
        return .success(nil)
    }

    func trackInAppMessageClickWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        guard let messageData = data["message"] as? String else {
            return .failure("InApp message data are invalid")
        }
        exponeaSDK.trackInAppMessageClickWithoutTrackingConsent(
            message: .init(
                mauiDataMap: messageData.json
            ),
            buttonText: data["buttonText"] as? String,
            buttonLink: data["buttonLink"] as? String
        )
        return .success(nil)
    }

    func trackInAppMessageClose(data: [String: Any]) -> MethodResult {
        guard let messageData = data["message"] as? String else {
            return .failure("InApp message data are invalid")
        }
        exponeaSDK.trackInAppMessageClose(
            message: .init(
                mauiDataMap: messageData.json
            ),
            buttonText: data["buttonText"] as? String,
            isUserInteraction: data["isUserInteraction"] as? Bool ?? false
        )
        return .success(nil)
    }

    func trackInAppMessageCloseWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        guard let messageData = data["message"] as? String else {
            return .failure("InApp message data are invalid")
        }
        exponeaSDK.trackInAppMessageCloseClickWithoutTrackingConsent(
            message: .init(
                mauiDataMap: messageData.json
            ),
            buttonText: data["buttonText"] as? String,
            isUserInteraction: data["isUserInteraction"] as? Bool ?? false
        )
        return .success(nil)
    }
}
