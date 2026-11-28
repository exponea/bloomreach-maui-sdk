//
//  SegmentationRegistry.swift
//  BloomreachSDKMauiIOS
//

import Foundation
import ExponeaSDK

/// One native segmentation callback per .NET SegmentationDataCallback registration, keyed by the ID issued
/// on the .NET side, so several registrations may observe the same category independently.
final class SegmentationRegistry {
    static let shared = SegmentationRegistry()

    private let lock = NSLock()
    private var callbacksById: [String: SegmentCallbackData] = [:]

    var count: Int {
        lock.lock()
        defer { lock.unlock() }
        return callbacksById.count
    }

    func register(callbackId: String, category: String, includeFirstLoad: Bool, onNewData: @escaping ([[String: String]]) -> Void) {
        let callbackData = SegmentCallbackData(
            category: SegmentCategory(type: category, data: []),
            isIncludeFirstLoad: includeFirstLoad
        ) { segments in
            onNewData(segments.toMauiList)
        }
        lock.lock()
        let previous = callbacksById.updateValue(callbackData, forKey: callbackId)
        lock.unlock()
        if let previous {
            SegmentationManager.shared.removeCallback(callbackData: previous)
        }
        SegmentationManager.shared.addCallback(callbackData: callbackData)
    }

    func unregister(callbackId: String) {
        lock.lock()
        let removed = callbacksById.removeValue(forKey: callbackId)
        lock.unlock()
        if let removed {
            SegmentationManager.shared.removeCallback(callbackData: removed)
        }
    }

    /// Native SDK drops all segmentation callbacks on stopIntegration; forget ours too.
    func releaseAll() {
        lock.lock()
        let all = Array(callbacksById.values)
        callbacksById.removeAll()
        lock.unlock()
        all.forEach { SegmentationManager.shared.removeCallback(callbackData: $0) }
    }
}

extension Array where Element == SegmentDTO {
    var toMauiList: [[String: String]] {
        map { ["id": $0.id, "segmentation_id": $0.segmentationId] }
    }
}

extension Array where Element == [String: String] {
    var jsonData: String? {
        guard let data = try? JSONSerialization.data(withJSONObject: self, options: []) else { return nil }
        return String(data: data, encoding: .utf8)
    }
}
