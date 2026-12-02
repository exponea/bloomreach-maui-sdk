//
//  MockExponea.swift
//  BloomreachSDKMauiIOSTests
//
//  Created by Ankmara on 20.09.2023.
//

import UIKit
import UserNotifications
import ExponeaSDK
import Foundation
import Nimble

@testable import BloomreachSDKMauiIOS

class MockExponea: ExponeaType {

    var inAppContentBlocksManager: ExponeaSDK.InAppContentBlocksManagerType?

    func configure(
        _ projectSettings: ExponeaSDK.Exponea.ProjectSettings,
        pushNotificationTracking: ExponeaSDK.Exponea.PushNotificationTracking,
        automaticSessionTracking: ExponeaSDK.Exponea.AutomaticSessionTracking,
        defaultProperties: [String: ExponeaSDK.JSONConvertible]?,
        inAppContentBlocksPlaceholders: [String]?,
        flushingSetup: ExponeaSDK.Exponea.FlushingSetup,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?
    ) { }

    func configure(
        projectToken: String,
        authorization: ExponeaSDK.Authorization,
        baseUrl: String?, appGroup: String?,
        defaultProperties: [String: ExponeaSDK.JSONConvertible]?,
        inAppContentBlocksPlaceholders: [String]?,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?
    ) { }

    func configure(
        projectToken: String,
        projectMapping: [ExponeaSDK.EventType: [ExponeaSDK.ExponeaProject]],
        authorization: ExponeaSDK.Authorization,
        baseUrl: String?,
        appGroup: String?,
        defaultProperties: [String: ExponeaSDK.JSONConvertible]?,
        inAppContentBlocksPlaceholders: [String]?,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?
    ) { }

    var appInboxProvider: ExponeaSDK.AppInboxProvider = DefaultAppInboxProvider()

    init() {}

    struct Call {
        let name: String
        let params: [Any?]
    }

    var calls: [Call] = []
    var responses: [String: Any] = [:]

    var isConfiguredValue: Bool = false
    var isConfigured: Bool {
        get {
            calls.append(Call(name: "isConfigured:get", params: []))
            return isConfiguredValue
        }
        set {
            calls.append(Call(name: "isConfigured:set", params: [newValue]))
            isConfiguredValue = newValue
        }
    }

    var configurationValue: ExponeaSDK.Configuration?
    var configuration: ExponeaSDK.Configuration? {
        get {
            calls.append(Call(name: "configuration:get", params: []))
            return configurationValue
        }
        set {
            calls.append(Call(name: "configuration:set", params: [newValue]))
            configurationValue = newValue
        }
    }

    var customerCookieValue: String?
    var customerCookie: String? {
        get {
            calls.append(Call(name: "customerCookie:get", params: []))
            return customerCookieValue
        }
        set {
            calls.append(Call(name: "customerCookie:set", params: [newValue]))
            customerCookieValue = newValue
        }
    }

    var flushingModeValue: FlushingMode = .automatic
    var flushingMode: FlushingMode {
        get {
            calls.append(Call(name: "flushingMode:get", params: []))
            return flushingModeValue
        }
        set {
            calls.append(Call(name: "flushingMode:set", params: [newValue]))
            flushingModeValue = newValue
        }
    }

    var pushNotificationsDelegateValue: PushNotificationManagerDelegate?
    var pushNotificationsDelegate: PushNotificationManagerDelegate? {
        get {
            calls.append(Call(name: "pushNotificationsDelegate:get", params: []))
            return pushNotificationsDelegateValue
        }
        set {
            calls.append(Call(name: "pushNotificationsDelegate:set", params: [newValue]))
            pushNotificationsDelegateValue = newValue
        }
    }

    var inAppMessagesDelegateValue: InAppMessageActionDelegate = TestDefaultInAppDelegate()

    var inAppMessagesDelegate: InAppMessageActionDelegate {
        get {
            calls.append(Call(name: "inAppMessagesDelegate:get", params: []))
            return inAppMessagesDelegateValue
        }
        set {
            calls.append(Call(name: "inAppMessagesDelegate:set", params: [newValue]))
            inAppMessagesDelegateValue = newValue
        }
    }

    var safeModeEnabledValue: Bool = false
    var safeModeEnabled: Bool {
        get { safeModeEnabledValue }
        set { safeModeEnabledValue = newValue }
    }

    var checkPushSetupValue: Bool = false
    var checkPushSetup: Bool {
        get {
            calls.append(Call(name: "checkPushSetup:get", params: []))
            return checkPushSetupValue
        }
        set {
            calls.append(Call(name: "checkPushSetup:set", params: [newValue]))
            checkPushSetupValue = newValue
        }
    }

    var defaultPropertiesValue: [String: JSONConvertible]?
    var defaultProperties: [String: JSONConvertible]? {
        get {
            calls.append(Call(name: "defaultProperties:get", params: []))
            return defaultPropertiesValue
        }
        set {
            calls.append(Call(name: "defaultProperties:set", params: [newValue]))
            defaultPropertiesValue = newValue
        }
    }

    func configure(
        _ projectSettings: Exponea.ProjectSettings,
        pushNotificationTracking: Exponea.PushNotificationTracking,
        automaticSessionTracking: Exponea.AutomaticSessionTracking,
        defaultProperties: [String: JSONConvertible]?,
        flushingSetup: Exponea.FlushingSetup,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?
    ) {
        calls.append(
            Call(
                name: "configure",
                params: [
                    pushNotificationTracking,
                    automaticSessionTracking,
                    defaultProperties,
                    flushingSetup,
                    allowDefaultCustomerProperties,
                    advancedAuthEnabled
                ]
            )
        )
    }

    func configure(
        projectToken: String,
        authorization: Authorization,
        baseUrl: String?,
        appGroup: String?,
        defaultProperties: [String: JSONConvertible]?,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?
    ) {
        fatalError("Not implemented")
    }

    func configure(
        projectToken: String,
        projectMapping: [EventType: [ExponeaProject]],
        authorization: Authorization,
        baseUrl: String?,
        appGroup: String?,
        defaultProperties: [String: JSONConvertible]?,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?
    ) {
        fatalError("Not implemented")
    }

    func configure(plistName: String) {
        fatalError("Not implemented")
    }

    func trackEvent(properties: [String: JSONConvertible], timestamp: Double?, eventType: String?) {
        calls.append(Call(name: "trackEvent", params: [properties, timestamp, eventType]))
    }

    func trackCampaignClick(url: URL, timestamp: Double?) {
        fatalError("Not implemented")
    }

    func trackPayment(properties: [String: JSONConvertible], timestamp: Double?) {
        fatalError("Not implemented")
    }

    func identifyCustomer(
        customerIds: [String: String]?,
        properties: [String: JSONConvertible],
        timestamp: Double?
    ) {
        calls.append(Call(name: "identifyCustomer", params: [customerIds, properties]))
    }

    func flushData() {
        calls.append(Call(name: "flushData", params: []))
    }

    /// Results of the next `flushData(completion:)` calls, in order; `.success(0)` once empty.
    var flushResults: [FlushResult] = []
    func flushData(completion: ((FlushResult) -> Void)?) {
        calls.append(Call(name: "flushData:completion", params: []))
        completion?(flushResults.isEmpty ? .success(0) : flushResults.removeFirst())
    }

    func trackPushToken(_ token: Data) {
        fatalError("Not implemented")
    }

    func trackPushToken(_ token: String?) {
        fatalError("Not implemented")
    }

    func handlePushNotificationToken(deviceToken: Data) {
        fatalError("Not implemented")
    }

    func trackPushOpened(with userInfo: [AnyHashable: Any]) {
        fatalError("Not implemented")
    }

    func handlePushNotificationOpened(response: UNNotificationResponse) {
        fatalError("Not implemented")
    }

    func handlePushNotificationOpened(userInfo: [AnyHashable: Any], actionIdentifier: String?) {
        fatalError("Not implemented")
    }

    func trackSessionStart() {
        calls.append(Call(name: "trackSessionStart", params: []))
    }

    func trackSessionEnd() {
        calls.append(Call(name: "trackSessionEnd", params: []))
    }

    func fetchRecommendation<T>(
        with options: RecommendationOptions,
        completion: @escaping (Result<RecommendationResponse<T>>) -> Void
    ) where T: RecommendationUserData {
        calls.append(Call(name: "fetchRecommendation", params: [options, completion]))
    }

    func fetchConsents(completion: @escaping (Result<ConsentsResponse>) -> Void) {
        calls.append(Call(name: "fetchConsents", params: [completion]))
    }

    func anonymize() {
        calls.append(Call(name: "anonymize", params: []))
    }

    func anonymize(exponeaProject: ExponeaProject, projectMapping: [EventType: [ExponeaProject]]?) {
        calls.append(Call(name: "anonymize", params: [exponeaProject, projectMapping]))
    }

    func trackInAppMessageClick(message: InAppMessage, buttonText: String?, buttonLink: String?) {
        calls.append(Call(name: "trackInAppMessageClick", params: [message, buttonText, buttonLink]))
    }

    func trackInAppMessageClose(message: InAppMessage) {
        calls.append(Call(name: "trackInAppMessageClose", params: [message]))
    }

    func trackPushOpenedWithoutTrackingConsent(with userInfo: [AnyHashable: Any]) {
        fatalError("Not implemented")
    }

    func handlePushNotificationOpenedWithoutTrackingConsent(userInfo: [AnyHashable: Any], actionIdentifier: String?) {
        calls.append(Call(name: "handlePushNotificationOpenedWithoutTrackingConsent", params: [userInfo, actionIdentifier]))
    }

    func trackInAppMessageClickWithoutTrackingConsent(
        message: ExponeaSDK.InAppMessage,
        buttonText: String?,
        buttonLink: String?
    ) {
        fatalError("Not implemented")
    }

    func trackInAppMessageCloseClickWithoutTrackingConsent(message: ExponeaSDK.InAppMessage) {
        fatalError("Not implemented")
    }

    func trackAppInboxOpened(message: ExponeaSDK.MessageItem) {
        calls.append(Call(name: "trackAppInboxOpened", params: [message]))
    }

    func trackAppInboxOpenedWithoutTrackingConsent(message: ExponeaSDK.MessageItem) {
        calls.append(Call(name: "trackAppInboxOpenedWithoutTrackingConsent", params: [message]))
    }

    func trackAppInboxClick(action: ExponeaSDK.MessageItemAction, message: ExponeaSDK.MessageItem) {
        calls.append(Call(name: "trackAppInboxClick", params: [action, message]))
    }

    func trackAppInboxClickWithoutTrackingConsent(
        action: ExponeaSDK.MessageItemAction,
        message: ExponeaSDK.MessageItem
    ) {
        calls.append(Call(name: "trackAppInboxClickWithoutTrackingConsent", params: [action, message]))
    }

    func markAppInboxAsRead(_ message: ExponeaSDK.MessageItem, completition: ((Bool) -> Void)?) {
        calls.append(Call(name: "markAppInboxAsRead", params: [message]))
        completition?(responses["markAppInboxAsRead"] as! Bool)
    }

    func getAppInboxButton() -> UIButton {
        calls.append(Call(name: "getAppInboxButton", params: []))
        return responses["getAppInboxButton"] as! UIButton
    }

    func getAppInboxListViewController() -> UIViewController {
        fatalError("Not implemented")
    }

    func getAppInboxDetailViewController(_ messageId: String) -> UIViewController {
        fatalError("Not implemented")
    }

    func fetchAppInbox(completion: @escaping (ExponeaSDK.Result<[ExponeaSDK.MessageItem]>) -> Void) {
        calls.append(Call(name: "fetchAppInbox", params: []))
        let response = responses["fetchAppInbox"] as! ExponeaSDK.Result<[ExponeaSDK.MessageItem]>
        completion(response)
    }

    func fetchAppInboxItem(
        _ messageId: String,
        completion: @escaping (ExponeaSDK.Result<ExponeaSDK.MessageItem>) -> Void
    ) {
        calls.append(Call(name: "fetchAppInboxItem", params: [messageId]))
        let response = responses["fetchAppInboxItem"] as! ExponeaSDK.Result<ExponeaSDK.MessageItem>
        completion(response)
    }

    func handlePushNotificationToken(token: String) {
        fatalError("Not implemented")
    }

    func trackPushReceived(content: UNNotificationContent) {
        fatalError("Not implemented")
    }

    func trackPushReceived(userInfo: [AnyHashable: Any]) {
        fatalError("Not implemented")
    }

    func trackPushReceivedWithoutTrackingConsent(content: UNNotificationContent) {
        fatalError("Not implemented")
    }

    func trackPushReceivedWithoutTrackingConsent(userInfo: [AnyHashable: Any]) {
        fatalError("Not implemented")
    }

    func trackInAppMessageCloseClickWithoutTrackingConsent(message: ExponeaSDK.InAppMessage, buttonText: String?, isUserInteraction: Bool?) {
        calls.append(Call(name: "trackInAppMessageCloseWithoutTrackingConsent", params: [message, isUserInteraction]))
    }

    func trackInAppMessageClose(message: ExponeaSDK.InAppMessage, buttonText: String?, isUserInteraction: Bool?) {
        calls.append(Call(name: "trackInAppMessageClose", params: [message, isUserInteraction]))
    }

    func trackInAppContentBlockClick(placeholderId: String, action: ExponeaSDK.InAppContentBlockAction, message: ExponeaSDK.InAppContentBlockResponse) {
        calls.append(Call(name: "trackInAppContentBlockClick", params: [placeholderId, action, message]))
    }

    func trackInAppContentBlockClickWithoutTrackingConsent(placeholderId: String, action: ExponeaSDK.InAppContentBlockAction, message: ExponeaSDK.InAppContentBlockResponse) {
        calls.append(Call(name: "trackInAppContentBlockClickWithoutTrackingConsent", params: [placeholderId, action, message]))
    }

    func trackInAppContentBlockClose(placeholderId: String, message: ExponeaSDK.InAppContentBlockResponse) {
        calls.append(Call(name: "trackInAppContentBlockClose", params: [placeholderId, message]))
    }

    func trackInAppContentBlockCloseWithoutTrackingConsent(placeholderId: String, message: ExponeaSDK.InAppContentBlockResponse) {
        calls.append(Call(name: "trackInAppContentBlockCloseWithoutTrackingConsent", params: [placeholderId, message]))
    }

    func trackInAppContentBlockShown(placeholderId: String, message: ExponeaSDK.InAppContentBlockResponse) {
        calls.append(Call(name: "trackInAppContentBlockShown", params: [placeholderId, message]))
    }

    func trackInAppContentBlockShownWithoutTrackingConsent(placeholderId: String, message: ExponeaSDK.InAppContentBlockResponse) {
        calls.append(Call(name: "trackInAppContentBlockShownWithoutTrackingConsent", params: [placeholderId, message]))
    }

    func trackInAppContentBlockError(placeholderId: String, message: ExponeaSDK.InAppContentBlockResponse, errorMessage: String) {
        calls.append(Call(name: "trackInAppContentBlockError", params: [placeholderId, message, errorMessage]))
    }

    func trackInAppContentBlockErrorWithoutTrackingConsent(placeholderId: String, message: ExponeaSDK.InAppContentBlockResponse, errorMessage: String) {
        calls.append(Call(name: "trackInAppContentBlockErrorWithoutTrackingConsent", params: [placeholderId, message, errorMessage]))
    }

    // MARK: - ExponeaSDK 5.x requirements not exercised by the MAUI wrapper tests

    var inAppContentBlocksController: (any RuntimeInContentBlockControllerType)?

    func configure(
        _ integrationConfig: any IntegrationType,
        pushNotificationTracking: ExponeaSDK.Exponea.PushNotificationTracking,
        automaticSessionTracking: ExponeaSDK.Exponea.AutomaticSessionTracking,
        defaultProperties: [String: ExponeaSDK.JSONConvertible]?,
        inAppContentBlocksPlaceholders: [String]?,
        flushingSetup: ExponeaSDK.Exponea.FlushingSetup,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?,
        manualSessionAutoClose: Bool,
        applicationID: String?
    ) { }

    func configure(
        projectToken: String,
        authorization: ExponeaSDK.Authorization,
        baseUrl: String?,
        appGroup: String?,
        defaultProperties: [String: ExponeaSDK.JSONConvertible]?,
        inAppContentBlocksPlaceholders: [String]?,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?,
        manualSessionAutoClose: Bool,
        applicationID: String?
    ) { }

    func configure(
        projectToken: String,
        projectMapping: [ExponeaSDK.EventType: [ExponeaSDK.ExponeaProject]],
        authorization: ExponeaSDK.Authorization,
        baseUrl: String?,
        appGroup: String?,
        defaultProperties: [String: ExponeaSDK.JSONConvertible]?,
        inAppContentBlocksPlaceholders: [String]?,
        allowDefaultCustomerProperties: Bool?,
        advancedAuthEnabled: Bool?,
        manualSessionAutoClose: Bool,
        applicationID: String?
    ) { }

    var configureSucceeds = true
    func configure(with configuration: ExponeaSDK.Configuration, authContext: CustomerIdentity?) {
        calls.append(Call(name: "configure", params: [configuration, authContext]))
        if configureSucceeds {
            isConfiguredValue = true
            configurationValue = configuration
        }
    }

    func anonymize(completion: (() -> Void)?) {
        anonymize()
        completion?()
    }

    func anonymize(exponeaIntegrationType: any ExponeaIntegrationType, exponeaProjectMapping: [EventType: [ExponeaProject]]?) {
        calls.append(Call(name: "anonymizeIntegration", params: [exponeaIntegrationType, exponeaProjectMapping]))
    }

    func clearLocalCustomerData(appGroup: String) {
        calls.append(Call(name: "clearLocalCustomerData", params: [appGroup]))
    }

    func stopIntegration() { }

    func stopIntegration(completion: (() -> Void)?) {
        calls.append(Call(name: "stopIntegration", params: []))
        completion?()
    }

    func fetchAppInboxMessages(completion: @escaping (ExponeaSDK.Result<[ExponeaSDK.MessageItem]>) -> Void) {
        fetchAppInbox(completion: completion)
    }

    func getAppInboxListViewController(onItemClicked: @escaping (ExponeaSDK.MessageItem, Int) -> Void) -> UIViewController {
        UIViewController()
    }

    var segmentsResponse: [SegmentDTO] = []
    func getSegments(force: Bool, category: SegmentCategory, result: @escaping TypeBlock<[SegmentDTO]>) {
        calls.append(Call(name: "getSegments", params: [force, category]))
        result(segmentsResponse)
    }

    func handleUniversalLink(_ userActivity: NSUserActivity) -> Bool { false }

    func identifyCustomer(context: CustomerIdentity, properties: [String: JSONConvertible], timestamp: Double?) {
        calls.append(Call(name: "identifyCustomerWithContext", params: [context, properties]))
    }

    var jwtErrorHandler: ((JwtErrorContext) -> Void)?
    func setJwtErrorHandler(_ handler: @escaping (JwtErrorContext) -> Void) {
        jwtErrorHandler = handler
    }

    func setSdkAuthToken(_ token: String) {
        calls.append(Call(name: "setSdkAuthToken", params: [token]))
    }

    func trackCurrentPushNotificationToken() { }

    func trackPushToken(_ token: String) {
        let optionalToken: String? = token
        trackPushToken(optionalToken)
    }

    func verifyMethodCalled(_ methodName: String) {
        expect(self.calls.first(where: { $0.name == methodName })).toNot(beNil())
    }

    func registerResponse(_ methodName: String, _ response: Any) {
        responses[methodName] = response
    }

    func getCapturedParams(_ methodName: String) -> [Any?] {
        return calls.first(where: { $0.name == methodName })?.params ?? []
    }
}

class TestDefaultInAppDelegate: InAppMessageActionDelegate {
    public let overrideDefaultBehavior = false
    public let trackActions = true

    public func inAppMessageShown(message: InAppMessage) {}
    public func inAppMessageError(message: InAppMessage?, errorMessage: String) {}
    public func inAppMessageClickAction(message: InAppMessage, button: InAppMessageButton) {}
    public func inAppMessageCloseAction(message: InAppMessage, button: InAppMessageButton?, interaction: Bool) {}
}

extension MockExponea: AutomaticSessionTrackingSettable {
    func setAutomaticSessionTracking(automaticSessionTracking: Exponea.AutomaticSessionTracking) {
        calls.append(Call(name: "setAutomaticSessionTracking", params: [automaticSessionTracking]))
    }

    /// Reads `enabled` and `timeout` of a recorded `Exponea.AutomaticSessionTracking`; the native SDK keeps them internal.
    static func sessionTracking(_ value: Any?) -> (enabled: Bool, timeout: Double)? {
        guard let value else { return nil }
        let fields = Mirror(reflecting: value).children.reduce(into: [String: Any]()) { result, child in
            if let label = child.label { result[label] = child.value }
        }
        guard let enabled = fields["enabled"] as? Bool, let timeout = fields["timeout"] as? Double else { return nil }
        return (enabled, timeout)
    }
}
