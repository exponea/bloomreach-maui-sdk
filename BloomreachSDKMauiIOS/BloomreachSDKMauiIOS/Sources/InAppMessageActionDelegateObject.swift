//
//  InAppMessageActionDelegateObject.swift
//  BloomreachSDKMauiIOS
//
//  Created by Ankmara on 20.09.2023.
//

import Foundation
import ExponeaSDK

final class InAppMessageActionDelegateObject: InAppMessageActionDelegate {

    let overrideDefaultBehavior: Bool
    let trackActions: Bool
    let completion: TypeBlock<MethodResult>?

    init(overrideDefaultBehavior: Bool, trackActions: Bool, completion: TypeBlock<MethodResult>?) {
        self.overrideDefaultBehavior = overrideDefaultBehavior
        self.trackActions = trackActions
        self.completion = completion
    }

    static func messageData(_ message: ExponeaSDK.InAppMessage) -> [String: Any] {
        var messageData: [String: Any] = [:]
        messageData["id"] = message.id
        messageData["name"] = message.name
        messageData["rawMessageType"] = message.rawMessageType
        messageData["rawFrequency"] = message.rawFrequency
        messageData["variantId"] = message.variantId
        messageData["variantName"] = message.variantName
        messageData["eventType"] = message.trigger.eventType
        messageData["priority"] = message.priority
        messageData["delayMS"] = message.delayMS
        messageData["timeoutMS"] = message.timeoutMS
        messageData["payloadHtml"] = message.payloadHtml
        messageData["isHtml"] = message.isHtml
        messageData["rawHasTrackingConsent"] = message.hasTrackingConsent
        messageData["consentCategoryTracking"] = message.consentCategoryTracking
        messageData["isRichText"] = message.isRichText
        return messageData
    }

    /// Payload shared with Android: `{type: show|action|close|error, message?, buttonText?, buttonLink?, isUserInteraction?, errorMessage?}`
    private func emit(
        type: String,
        message: ExponeaSDK.InAppMessage?,
        button: ExponeaSDK.InAppMessageButton? = nil,
        interaction: Bool? = nil,
        errorMessage: String? = nil
    ) {
        guard let completion else { return }
        var data: [String: Any] = ["type": type]
        data["message"] = message.map { Self.messageData($0).jsonData as Any }
        data["buttonText"] = button?.text
        data["buttonLink"] = button?.url
        data["isUserInteraction"] = interaction
        data["errorMessage"] = errorMessage
        completion(.success(data.jsonData))
    }

    func inAppMessageShown(message: InAppMessage) {
        emit(type: "show", message: message)
    }

    func inAppMessageError(message: InAppMessage?, errorMessage: String) {
        emit(type: "error", message: message, errorMessage: errorMessage)
    }

    func inAppMessageClickAction(message: InAppMessage, button: InAppMessageButton) {
        emit(type: "action", message: message, button: button, interaction: true)
    }

    func inAppMessageCloseAction(message: InAppMessage, button: InAppMessageButton?, interaction: Bool) {
        emit(type: "close", message: message, button: button, interaction: interaction)
    }
}
