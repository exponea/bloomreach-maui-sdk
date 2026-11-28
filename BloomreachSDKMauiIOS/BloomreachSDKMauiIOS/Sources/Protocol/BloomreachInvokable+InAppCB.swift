//
//  BloomreachInvokable+InAppCB.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

public extension BloomreachInvokable {

    func getInAppContentBlocksPlaceholder(params: [String: Any], actionUpdateCallback: @escaping TypeBlock<InAppContentBlockUpdateData>) -> MethodResultForUI {
        guard let placeholderId = params["placeholderId"] as? String else {
            return .missingProperty("placeholderId")
        }
        let invokeDefault = params["invokeDefault"] as? Bool ?? true
        let placeholderView = StaticInAppContentBlockView(placeholder: placeholderId) { heightUpdate in
            actionUpdateCallback(InAppContentBlockUpdateData(
                onHeightUpdate: heightUpdate,
                placeholderId: placeholderId
            ))
        }
        placeholderView.behaviourCallback = InAppContentBlockCallbackProxy(
            originalBehaviour: placeholderView.behaviourCallback,
            invokeDefault: invokeDefault,
            target: actionUpdateCallback
        )
        placeholderView.contentReadyCompletion = { contentReady in
            actionUpdateCallback(InAppContentBlockUpdateData(
                onContentReady: contentReady,
                placeholderId: placeholderId
            ))
        }
        return .success(placeholderView)
    }

    func trackInAppContentBlockClick(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlockWithAction(data)
        guard let placeholderId = dataParsing.placeholderId,
              let action = dataParsing.action,
              let contentBlock = dataParsing.contentBlock else {
            return dataParsing.error ?? .failure("Tracking of InApp content block click got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockClick(
            placeholderId: placeholderId,
            action: action,
            message: contentBlock
        )
        return .success(nil)
    }

    func trackInAppContentBlockClickWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlockWithAction(data)
        guard let placeholderId = dataParsing.placeholderId,
              let action = dataParsing.action,
              let contentBlock = dataParsing.contentBlock else {
            return dataParsing.error ?? .failure("Tracking of InApp content block click got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockClickWithoutTrackingConsent(
            placeholderId: placeholderId,
            action: action,
            message: contentBlock
        )
        return .success(nil)
    }

    func trackInAppContentBlockShown(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlock(data)
        guard let placeholderId = dataParsing.placeholderId,
              let contentBlock = dataParsing.contentBlock else {
            return dataParsing.error ?? .failure("Tracking of InApp content block show got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockShown(
            placeholderId: placeholderId,
            message: contentBlock
        )
        return .success(nil)
    }

    func trackInAppContentBlockShownWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlock(data)
        guard let placeholderId = dataParsing.placeholderId,
              let contentBlock = dataParsing.contentBlock else {
            return dataParsing.error ?? .failure("Tracking of InApp content block show got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockShownWithoutTrackingConsent(
            placeholderId: placeholderId,
            message: contentBlock
        )
        return .success(nil)
    }

    func trackInAppContentBlockClose(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlock(data)
        guard let placeholderId = dataParsing.placeholderId,
              let contentBlock = dataParsing.contentBlock else {
            return dataParsing.error ?? .failure("Tracking of InApp content block close got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockClose(
            placeholderId: placeholderId,
            message: contentBlock
        )
        return .success(nil)
    }

    func trackInAppContentBlockCloseWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlock(data)
        guard let placeholderId = dataParsing.placeholderId,
              let contentBlock = dataParsing.contentBlock else {
            return dataParsing.error ?? .failure("Tracking of InApp content block close got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockCloseWithoutTrackingConsent(
            placeholderId: placeholderId,
            message: contentBlock
        )
        return .success(nil)
    }

    func trackInAppContentBlockError(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlockWithError(data)
        guard let placeholderId = dataParsing.placeholderId,
              let contentBlock = dataParsing.contentBlock,
              let errorMessage = dataParsing.errorMessage else {
            return dataParsing.error ?? .failure("Tracking of InApp content block error got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockError(
            placeholderId: placeholderId,
            message: contentBlock,
            errorMessage: errorMessage
        )
        return .success(nil)
    }

    func trackInAppContentBlockErrorWithoutTrackingConsent(data: [String: Any]) -> MethodResult {
        let dataParsing = parseInAppContentBlockWithError(data)
        guard let placeholderId = dataParsing.placeholderId,
              let contentBlock = dataParsing.contentBlock,
              let errorMessage = dataParsing.errorMessage else {
            return dataParsing.error ?? .failure("Tracking of InApp content block error got invalid data, see logs")
        }
        exponeaSDK.trackInAppContentBlockErrorWithoutTrackingConsent(
            placeholderId: placeholderId,
            message: contentBlock,
            errorMessage: errorMessage
        )
        return .success(nil)
    }

    // swiftlint:disable:next large_tuple
    private func parseInAppContentBlockWithAction(_ source: [String: Any]) -> (
        placeholderId: String?,
        action: InAppContentBlockAction?,
        contentBlock: InAppContentBlockResponse?,
        error: MethodResult?
    ) {
        guard let placeholderId = source["placeholderId"] as? String else {
            return (nil, nil, nil, .missingProperty("placeholderId"))
        }
        guard let actionMap = source["action"] as? [String: Any] else {
            return (nil, nil, nil, .missingProperty("action"))
        }
        guard let action = InAppContentBlockAction(mauiDataMap: actionMap) else {
            return (nil, nil, nil, .invalidData("action"))
        }
        guard let contentBlockMap = source["contentBlock"] as? [String: Any] else {
            return (nil, nil, nil, .missingProperty("contentBlock"))
        }
        guard let contentBlock = InAppContentBlockResponse(mauiDataMap: contentBlockMap) else {
            return (nil, nil, nil, .invalidData("contentBlock"))
        }
        return (placeholderId, action, contentBlock, nil)
    }

    // swiftlint:disable:next large_tuple
    private func parseInAppContentBlock(_ source: [String: Any]) -> (
        placeholderId: String?,
        contentBlock: InAppContentBlockResponse?,
        error: MethodResult?
    ) {
        guard let placeholderId = source["placeholderId"] as? String else {
            return (nil, nil, .missingProperty("placeholderId"))
        }
        guard let contentBlockMap = source["contentBlock"] as? [String: Any] else {
            return (nil, nil, .missingProperty("contentBlock"))
        }
        guard let contentBlock = InAppContentBlockResponse(mauiDataMap: contentBlockMap) else {
            return (nil, nil, .invalidData("contentBlock"))
        }
        return (placeholderId, contentBlock, nil)
    }

    // swiftlint:disable:next large_tuple
    private func parseInAppContentBlockWithError(_ source: [String: Any]) -> (
        placeholderId: String?,
        contentBlock: InAppContentBlockResponse?,
        errorMessage: String?,
        error: MethodResult?
    ) {
        guard let placeholderId = source["placeholderId"] as? String else {
            return (nil, nil, nil, .missingProperty("placeholderId"))
        }
        guard let errorMessage = source["errorMessage"] as? String else {
            return (nil, nil, nil, .missingProperty("errorMessage"))
        }
        guard let contentBlockMap = source["contentBlock"] as? [String: Any] else {
            return (nil, nil, nil, .missingProperty("contentBlock"))
        }
        guard let contentBlock = InAppContentBlockResponse(mauiDataMap: contentBlockMap) else {
            return (nil, nil, nil, .invalidData("contentBlock"))
        }
        return (placeholderId, contentBlock, errorMessage, nil)
    }
}

public struct InAppContentBlockUpdateData {
    let methodName: String
    let placeholderId: String
    let contentBlock: [String: Any]?
    let action: [String: Any]?
    let errorMessage: String?
    let contentReadyUpdate: Bool?
    let heightUpdate: String?
    init(onHeightUpdate: Int?, placeholderId: String) {
        self.methodName = "onHeightUpdate"
        self.placeholderId = placeholderId
        self.contentBlock = nil
        self.action = nil
        self.errorMessage = nil
        self.contentReadyUpdate = nil
        self.heightUpdate = String(onHeightUpdate ?? 0)
    }
    init(onContentReady: Bool?, placeholderId: String) {
        self.methodName = "onContentReady"
        self.placeholderId = placeholderId
        self.contentBlock = nil
        self.action = nil
        self.errorMessage = nil
        self.contentReadyUpdate = onContentReady
        self.heightUpdate = nil
    }
    init(onActionClicked: InAppContentBlockAction?, contentBlock: InAppContentBlockResponse?, placeholderId: String) {
        self.methodName = "onActionClicked"
        self.placeholderId = placeholderId
        self.contentBlock = contentBlock?.mauiJson
        self.action = onActionClicked?.mauiJson
        self.errorMessage = nil
        self.contentReadyUpdate = nil
        self.heightUpdate = nil
    }
    init(onCloseClicked: InAppContentBlockResponse?, placeholderId: String) {
        self.methodName = "onCloseClicked"
        self.placeholderId = placeholderId
        self.contentBlock = onCloseClicked?.mauiJson
        self.action = nil
        self.errorMessage = nil
        self.contentReadyUpdate = nil
        self.heightUpdate = nil
    }
    init(onError: String?, contentBlock: InAppContentBlockResponse?, placeholderId: String) {
        self.methodName = "onError"
        self.placeholderId = placeholderId
        self.contentBlock = contentBlock?.mauiJson
        self.action = nil
        self.errorMessage = onError
        self.contentReadyUpdate = nil
        self.heightUpdate = nil
    }
    init(onMessageShown: InAppContentBlockResponse?, placeholderId: String) {
        self.methodName = "onMessageShown"
        self.placeholderId = placeholderId
        self.contentBlock = onMessageShown?.mauiJson
        self.action = nil
        self.errorMessage = nil
        self.contentReadyUpdate = nil
        self.heightUpdate = nil
    }
    init(onNoMessageFound: String) {
        self.methodName = "onNoMessageFound"
        self.placeholderId = onNoMessageFound
        self.contentBlock = nil
        self.action = nil
        self.errorMessage = nil
        self.contentReadyUpdate = nil
        self.heightUpdate = nil
    }
    var toMauiMap: [String: Any] {
        var map: [String: Any] = [:]
        map["methodName"] = methodName
        map["placeholderId"] = placeholderId
        if let contentBlock {
            map["contentBlock"] = contentBlock
        }
        if let action {
            map["action"] = action
        }
        if let errorMessage {
            map["errorMessage"] = errorMessage
        }
        if let contentReadyUpdate {
            map["contentReadyUpdate"] = contentReadyUpdate
        }
        if let heightUpdate {
            map["heightUpdate"] = heightUpdate
        }
        return map
    }
}

private struct InAppContentBlockCallbackProxy: InAppContentBlockCallbackType {
    let originalBehaviour: InAppContentBlockCallbackType
    let invokeDefault: Bool
    let target: TypeBlock<InAppContentBlockUpdateData>
    func onMessageShown(placeholderId: String, contentBlock: ExponeaSDK.InAppContentBlockResponse) {
        if invokeDefault {
            originalBehaviour.onMessageShown(placeholderId: placeholderId, contentBlock: contentBlock)
        }
        target(InAppContentBlockUpdateData(
            onMessageShown: contentBlock,
            placeholderId: placeholderId
        ))
    }
    func onNoMessageFound(placeholderId: String) {
        if invokeDefault {
            originalBehaviour.onNoMessageFound(placeholderId: placeholderId)
        }
        target(InAppContentBlockUpdateData(
            onNoMessageFound: placeholderId
        ))
    }
    func onError(placeholderId: String, contentBlock: ExponeaSDK.InAppContentBlockResponse?, errorMessage: String) {
        if invokeDefault {
            originalBehaviour.onError(placeholderId: placeholderId, contentBlock: contentBlock, errorMessage: errorMessage)
        }
        target(InAppContentBlockUpdateData(
            onError: errorMessage,
            contentBlock: contentBlock,
            placeholderId: placeholderId
        ))
    }
    func onCloseClicked(placeholderId: String, contentBlock: ExponeaSDK.InAppContentBlockResponse) {
        if invokeDefault {
            originalBehaviour.onCloseClicked(placeholderId: placeholderId, contentBlock: contentBlock)
        }
        target(InAppContentBlockUpdateData(
            onCloseClicked: contentBlock,
            placeholderId: placeholderId
        ))
    }
    func onActionClicked(placeholderId: String, contentBlock: ExponeaSDK.InAppContentBlockResponse, action: ExponeaSDK.InAppContentBlockAction) {
        if invokeDefault {
            originalBehaviour.onActionClicked(placeholderId: placeholderId, contentBlock: contentBlock, action: action)
        }
        target(InAppContentBlockUpdateData(
            onActionClicked: action,
            contentBlock: contentBlock,
            placeholderId: placeholderId
        ))
    }
    func onActionClickedSafari(placeholderId: String, contentBlock: ExponeaSDK.InAppContentBlockResponse, action: ExponeaSDK.InAppContentBlockAction) {
        if invokeDefault {
            originalBehaviour.onActionClickedSafari(placeholderId: placeholderId, contentBlock: contentBlock, action: action)
        }
        target(InAppContentBlockUpdateData(
            onActionClicked: action,
            contentBlock: contentBlock,
            placeholderId: placeholderId
        ))
    }
}
