//
//  PushNotificationManagerDelegateObject.swift
//  BloomreachSDKMauiIOS
//
//  Created by Ankmara on 18.09.2023.
//

import Foundation
import ExponeaSDK

/// Single, long-lived push delegate. The native SDK keeps `pushNotificationsDelegate` weakly,
/// so the shared instance keeps it alive. Opened and silent pushes go to separate callbacks and are
/// buffered until the MAUI side registers the corresponding callback.
final class MauiPushNotificationDelegate: PushNotificationManagerDelegate {

    static let shared = MauiPushNotificationDelegate()

    private let lock = NSLock()
    private var openedCompletion: TypeBlock<MethodResult>?
    private var receivedCompletion: TypeBlock<MethodResult>?
    private var pendingOpened: [String: Any]?
    private var pendingReceived: [[AnyHashable: Any]] = []

    func setOpenedCompletion(_ completion: TypeBlock<MethodResult>?) {
        lock.lock()
        openedCompletion = completion
        let pending = completion == nil ? nil : pendingOpened
        if pending != nil { pendingOpened = nil }
        lock.unlock()
        if let pending {
            completion?(.success(pending.jsonData))
        }
    }

    func setReceivedCompletion(_ completion: TypeBlock<MethodResult>?) {
        lock.lock()
        receivedCompletion = completion
        let pending = completion == nil ? [] : pendingReceived
        if completion != nil { pendingReceived = [] }
        lock.unlock()
        pending.forEach { completion?(.success($0.jsonData)) }
    }

    func pushNotificationOpened(with action: ExponeaNotificationActionType, value: String?, extraData: [AnyHashable: Any]?) {
        let payload = Self.openedPayload(action: action, value: value, extraData: extraData)
        lock.lock()
        let completion = openedCompletion
        if completion == nil {
            // keep only the latest open, like the Android wrapper
            pendingOpened = payload
        }
        lock.unlock()
        completion?(.success(payload.jsonData))
    }

    func silentPushNotificationReceived(extraData: [AnyHashable: Any]?) {
        let data = extraData ?? [:]
        lock.lock()
        let completion = receivedCompletion
        if completion == nil {
            pendingReceived.append(data)
        }
        lock.unlock()
        completion?(.success(data.jsonData))
    }

    /// Same shape on both platforms: `{actionType: app|deeplink|web, url?, attributes?}`.
    static func openedPayload(action: ExponeaNotificationActionType, value: String?, extraData: [AnyHashable: Any]?) -> [String: Any] {
        var payload: [String: Any] = ["actionType": actionTypeString(action)]
        if let value, !value.isEmpty {
            payload["url"] = value
        }
        if let extraData {
            payload["attributes"] = Dictionary(uniqueKeysWithValues: extraData.map { ("\($0.key)", $0.value) })
        }
        return payload
    }

    static func actionTypeString(_ action: ExponeaNotificationActionType) -> String {
        switch action {
        case .browser: return "web"
        case .deeplink: return "deeplink"
        default: return "app"
        }
    }
}
