import Foundation
import ExponeaSDK

final class FakeContentBlockController: RuntimeInContentBlockControllerType {
    var prefetchResult: [String: InAppContentBlockAvailability] = [:]
    var availabilityResult: InAppContentBlockAvailabilityDecision = .timedOut
    var prefetchCalls: [(ids: [String], deadline: TimeInterval?)] = []
    var availabilityCalls: [(id: String, deadline: TimeInterval)] = []
    // swiftlint:disable:next large_tuple
    var invalidateCalls: [(ids: [String], reason: String, mode: InAppContentBlockInvalidateMode)] = []

    func prefetch(ids: [String], deadline: TimeInterval?) async -> [String: InAppContentBlockAvailability] {
        prefetchCalls.append((ids, deadline))
        return prefetchResult
    }

    func prefetch(ids: [String], deadline: TimeInterval?, completion: @escaping ([String: InAppContentBlockAvailability]) -> Void) {
        prefetchCalls.append((ids, deadline))
        completion(prefetchResult)
    }

    func invalidate(ids: [String], reason: String, mode: InAppContentBlockInvalidateMode) {
        invalidateCalls.append((ids, reason, mode))
    }

    func availability(id: String, deadline: TimeInterval) async -> InAppContentBlockAvailabilityDecision {
        availabilityCalls.append((id, deadline))
        return availabilityResult
    }

    func availability(id: String, deadline: TimeInterval, completion: @escaping (InAppContentBlockAvailabilityDecision) -> Void) {
        availabilityCalls.append((id, deadline))
        completion(availabilityResult)
    }
}
