//
//  ContentBlockController.swift
//  BloomreachSDKMauiIOS
//

import Foundation
import ExponeaSDK

// Runtime in-app content block controller: warm, query and invalidate placeholder content.
// Deadlines arrive in milliseconds (shared .NET API); the iOS SDK expects seconds.

private extension InAppContentBlockAvailability {
    var mauiValue: String {
        switch self {
        case .ready: return "ready"
        case .loading: return "loading"
        case .empty: return "empty"
        @unknown default: return "unknown"
        }
    }
}

extension BloomreachInvokable {
    private var controllerUnavailable: MethodResult {
        .failure("In-app content blocks controller is unavailable; configure the SDK first")
    }

    func inAppContentBlocksPrefetch(data: [String: Any], completion: TypeBlock<MethodResult>?) {
        guard let controller = exponeaSDK.inAppContentBlocksController else {
            completion?(controllerUnavailable)
            return
        }
        guard let ids = data["ids"] as? [String] else {
            completion?(.missingProperty("ids"))
            return
        }
        let deadline = (data["deadlineMs"] as? Double).map { $0 / 1000 }
        controller.prefetch(ids: ids, deadline: deadline) { availability in
            completion?(.success(availability.mapValues { $0.mauiValue }.jsonData))
        }
    }

    func inAppContentBlocksAvailability(data: [String: Any], completion: TypeBlock<MethodResult>?) {
        guard let controller = exponeaSDK.inAppContentBlocksController else {
            completion?(controllerUnavailable)
            return
        }
        guard let id = data["id"] as? String else {
            completion?(.missingProperty("id"))
            return
        }
        guard let deadlineMs = data["deadlineMs"] as? Double else {
            completion?(.missingProperty("deadlineMs"))
            return
        }
        controller.availability(id: id, deadline: deadlineMs / 1000) { decision in
            let result: [String: String]
            switch decision {
            case let .resolved(availability):
                result = ["status": "resolved", "availability": availability.mauiValue]
            case .timedOut:
                result = ["status": "timedOut"]
            @unknown default:
                result = ["status": "unknown"]
            }
            completion?(.success(result.jsonData))
        }
    }

    func inAppContentBlocksInvalidate(data: [String: Any]) -> MethodResult {
        guard let controller = exponeaSDK.inAppContentBlocksController else {
            return controllerUnavailable
        }
        guard let ids = data["ids"] as? [String] else {
            return .missingProperty("ids")
        }
        let mode: InAppContentBlockInvalidateMode
        switch data["mode"] as? String ?? "eager" {
        case "eager": mode = .eager
        case "lazy": mode = .lazy
        case let other: return .failure("Invalid invalidate mode '\(other)'")
        }
        controller.invalidate(ids: ids, reason: data["reason"] as? String ?? "maui", mode: mode)
        return .success(nil)
    }
}
