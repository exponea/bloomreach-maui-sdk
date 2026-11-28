//
//  ContentBlockCarousel.swift
//  BloomreachSDKMauiIOS
//

import Foundation
import UIKit
import ExponeaSDK

/// Forwards carousel events to .NET; field usage depends on methodName (same shape as the Android wrapper).
final class MauiContentBlockCarouselCallback: DefaultContentBlockCarouselCallback {
    var overrideDefaultBehavior: Bool
    var trackActions: Bool
    private let send: ([String: Any]) -> Void

    init(overrideDefaultBehavior: Bool, trackActions: Bool, send: @escaping ([String: Any]) -> Void) {
        self.overrideDefaultBehavior = overrideDefaultBehavior
        self.trackActions = trackActions
        self.send = send
    }

    func onMessageShown(placeholderId: String, contentBlock: InAppContentBlockResponse, index: Int, count: Int) {
        send(["methodName": "onMessageShown", "placeholderId": placeholderId, "contentBlock": contentBlock.mauiJson, "index": index, "count": count])
    }

    func onMessagesChanged(count: Int, messages: [InAppContentBlockResponse]) {
        send(["methodName": "onMessagesChanged", "count": count, "contentBlocks": messages.map { $0.mauiJson }])
    }

    func onNoMessageFound(placeholderId: String) {
        send(["methodName": "onNoMessageFound", "placeholderId": placeholderId])
    }

    func onError(placeholderId: String, contentBlock: InAppContentBlockResponse?, errorMessage: String) {
        var data: [String: Any] = ["methodName": "onError", "placeholderId": placeholderId, "errorMessage": errorMessage]
        data["contentBlock"] = contentBlock?.mauiJson
        send(data)
    }

    func onCloseClicked(placeholderId: String, contentBlock: InAppContentBlockResponse) {
        send(["methodName": "onCloseClicked", "placeholderId": placeholderId, "contentBlock": contentBlock.mauiJson])
    }

    func onActionClickedSafari(placeholderId: String, contentBlock: InAppContentBlockResponse, action: InAppContentBlockAction) {
        send(["methodName": "onActionClicked", "placeholderId": placeholderId, "contentBlock": contentBlock.mauiJson, "action": action.mauiJson])
    }

    func onHeightUpdate(placeholderId: String, height: CGFloat) {
        send(["methodName": "onHeightUpdate", "placeholderId": placeholderId, "height": Int(height.rounded())])
    }
}

/// Answers to filter/sort requests sent to .NET. .NET answers synchronously from within the send call,
/// so the answer is available as soon as send returns.
final class MauiCarouselSelectorResponses {
    static let shared = MauiCarouselSelectorResponses()
    private let lock = NSLock()
    private var responses: [String: [String]] = [:]

    func put(requestId: String, ids: [String]) {
        lock.lock(); defer { lock.unlock() }
        responses[requestId] = ids
    }

    func take(requestId: String) -> [String]? {
        lock.lock(); defer { lock.unlock() }
        return responses.removeValue(forKey: requestId)
    }
}

/// Carousel whose content .NET can filter and sort; falls back to the native behaviour without an answer.
final class MauiCarouselInAppContentBlockView: CarouselInAppContentBlockView {
    var customFilter = false
    var customSort = false
    var send: (([String: Any]) -> Void)?

    override func filterContentBlocks(
        placeholder: String,
        continueCallback: TypeBlock<[InAppContentBlockResponse]>?,
        expiredCompletion: EmptyBlock?
    ) {
        super.filterContentBlocks(placeholder: placeholder, continueCallback: { [weak self] filtered in
            guard let self, self.customFilter else {
                continueCallback?(filtered)
                return
            }
            continueCallback?(self.request("filterContentBlocks", filtered, id: { $0.id }, json: { $0.mauiJson }) ?? filtered)
        }, expiredCompletion: expiredCompletion)
    }

    override func sortContentBlocks(data: [StaticReturnData]) -> [StaticReturnData] {
        // .NET receives the default order and may reorder it
        let sorted = super.sortContentBlocks(data: data)
        guard customSort else { return sorted }
        let withMessage = sorted.filter { $0.message != nil }
        guard let reordered = request("sortContentBlocks", withMessage, id: { $0.message?.id ?? "" }, json: { $0.message?.mauiJson ?? [:] }) else {
            return sorted
        }
        // .NET only sees blocks with a message; keep the others after them, as Android does
        return reordered + sorted.filter { $0.message == nil }
    }

    private func request<T>(_ methodName: String, _ source: [T], id: (T) -> String, json: (T) -> Any) -> [T]? {
        let requestId = UUID().uuidString
        send?(["methodName": methodName, "requestId": requestId, "contentBlocks": source.map(json)])
        guard let ids = MauiCarouselSelectorResponses.shared.take(requestId: requestId) else {
            Exponea.logger.log(.warning, message: "InAppCbCarousel: no answer to \(methodName) from .NET, using default behaviour")
            return nil
        }
        var byId: [String: T] = [:]
        source.forEach { byId[id($0)] = $0 }
        return ids.compactMap { byId[$0] }
    }
}

/// Hosts the native carousel for a MAUI handler and drives its lifecycle:
/// load and start rotating when shown, resume on re-entering a window, release when removed by the handler.
final class MauiContentBlockCarouselContainer: UIView {
    let carousel: CarouselInAppContentBlockView
    private var loaded = false

    init(carousel: CarouselInAppContentBlockView) {
        self.carousel = carousel
        super.init(frame: .zero)
        addSubview(carousel)
        // Do not pin the bottom edge: it breaks the carousel's internal content-ready/height flow.
        carousel.translatesAutoresizingMaskIntoConstraints = false
        NSLayoutConstraint.activate([
            carousel.topAnchor.constraint(equalTo: topAnchor),
            carousel.leadingAnchor.constraint(equalTo: leadingAnchor),
            carousel.trailingAnchor.constraint(equalTo: trailingAnchor)
        ])
    }

    required init?(coder: NSCoder) {
        fatalError("init(coder:) is not supported")
    }

    override func didMoveToWindow() {
        super.didMoveToWindow()
        guard window != nil else { return }
        if !loaded {
            loaded = true
            carousel.reload()
        }
        carousel.continueWithTimer()
    }

    override func willMove(toSuperview newSuperview: UIView?) {
        super.willMove(toSuperview: newSuperview)
        if newSuperview == nil && superview != nil {
            carousel.release()
            // a re-attached container (re-parented view, recycled cell) must load again
            loaded = false
        }
    }
}

extension BloomreachInvokable {
    func getInAppContentBlocksCarousel(params: [String: Any], send: @escaping ([String: Any]) -> Void) -> MethodResultForUI {
        guard let placeholderId = params["placeholderId"] as? String else {
            return .missingProperty("placeholderId")
        }
        let callback = MauiContentBlockCarouselCallback(
            overrideDefaultBehavior: params["overrideDefaultBehavior"] as? Bool ?? false,
            trackActions: params["trackActions"] as? Bool ?? true,
            send: send
        )
        // 0 / missing means the native default (no limit, 3 s delay)
        let maxMessagesCount = (params["maxMessagesCount"] as? Int).flatMap { $0 > 0 ? $0 : nil } ?? 0
        let scrollDelay = (params["scrollDelay"] as? Double).flatMap { $0 > 0 ? $0 : nil } ?? 3
        let carousel = MauiCarouselInAppContentBlockView(
            placeholder: placeholderId,
            maxMessagesCount: maxMessagesCount,
            scrollDelay: scrollDelay,
            behaviourCallback: callback
        )
        carousel.customFilter = params["customFilter"] as? Bool ?? false
        carousel.customSort = params["customSort"] as? Bool ?? false
        carousel.send = send
        return .success(MauiContentBlockCarouselContainer(carousel: carousel))
    }
}

extension BloomreachInvokable {
    func contentBlockCarouselSelectorResponse(data: [String: Any]) -> MethodResult {
        guard let requestId = data["requestId"] as? String else {
            return .failure("Property 'requestId' is required.")
        }
        MauiCarouselSelectorResponses.shared.put(requestId: requestId, ids: data["ids"] as? [String] ?? [])
        return .success(nil)
    }
}
