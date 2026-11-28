//
//  InAppContentBlockTests.swift
//  BloomreachSDKMauiIOSTests
//
//  Created by Adam Mihalik on 24/05/2024.
//

import XCTest
import Foundation
import Nimble
import Quick
import UIKit
import UserNotifications
import ExponeaSDK

@testable import BloomreachSDKMauiIOS

class InAppContentBlockTests: QuickSpec {

    override  func spec() {
        var exponeaMock = MockExponea()
        beforeEach {
            // reset all
            exponeaMock = MockExponea()
            // set mock to use
            BloomreachSdkIOS.instance.setupExponeaSDK(type: exponeaMock)
        }

        it("Runtime controller prefetch converts deadline and maps availability") {
            let mock = MockExponea()
            let controller = FakeContentBlockController()
            controller.prefetchResult = ["a": .ready, "b": .loading, "c": .empty]
            mock.inAppContentBlocksController = controller
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var result: MethodResult?
            BloomreachSdkIOS.instance.inAppContentBlocksPrefetch(data: ["ids": ["a", "b", "c"], "deadlineMs": 1500.0]) { result = $0 }
            expect(controller.prefetchCalls.first?.ids).to(equal(["a", "b", "c"]))
            expect(controller.prefetchCalls.first?.deadline).to(equal(1.5))
            let parsed = try? JSONSerialization.jsonObject(with: result!.data.data(using: .utf8)!) as? [String: String]
            expect(parsed).to(equal(["a": "ready", "b": "loading", "c": "empty"]))
        }

        it("Runtime controller availability and invalidate") {
            let mock = MockExponea()
            let controller = FakeContentBlockController()
            controller.availabilityResult = .resolved(.ready)
            mock.inAppContentBlocksController = controller
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var result: MethodResult?
            BloomreachSdkIOS.instance.inAppContentBlocksAvailability(data: ["id": "a", "deadlineMs": 250.0]) { result = $0 }
            expect(controller.availabilityCalls.first?.deadline).to(equal(0.25))
            let parsed = try? JSONSerialization.jsonObject(with: result!.data.data(using: .utf8)!) as? [String: String]
            expect(parsed).to(equal(["status": "resolved", "availability": "ready"]))
            expect(BloomreachSdkIOS.instance.inAppContentBlocksInvalidate(data: ["ids": ["a"], "reason": "r", "mode": "lazy"]).success).to(beTrue())
            expect(controller.invalidateCalls.first?.mode).to(equal(.lazy))
            expect(BloomreachSdkIOS.instance.inAppContentBlocksInvalidate(data: ["ids": ["a"], "mode": "weird"]).success).to(beFalse())
        }

        it("Runtime controller unavailable when not configured") {
            BloomreachSdkIOS.instance.setupExponeaSDK(type: MockExponea())
            var result: MethodResult?
            BloomreachSdkIOS.instance.inAppContentBlocksPrefetch(data: ["ids": ["a"]]) { result = $0 }
            expect(result?.success).to(beFalse())
            expect(BloomreachSdkIOS.instance.inAppContentBlocksInvalidate(data: ["ids": ["a"]]).success).to(beFalse())
        }

        it("Carousel callback forwards events in MAUI format") {
            var events: [[String: Any]] = []
            let callback = MauiContentBlockCarouselCallback(overrideDefaultBehavior: true, trackActions: false) { events.append($0) }
            let contentBlock = InAppContentBlockTests.createContentBlock()
            callback.onMessageShown(placeholderId: "carousel1", contentBlock: contentBlock, index: 1, count: 3)
            callback.onMessagesChanged(count: 2, messages: [contentBlock, contentBlock])
            callback.onActionClickedSafari(placeholderId: "carousel1", contentBlock: contentBlock, action: InAppContentBlockTests.createContentBlockAction())
            callback.onHeightUpdate(placeholderId: "carousel1", height: 239.6)
            callback.onNoMessageFound(placeholderId: "carousel1")
            expect(events.map { $0["methodName"] as? String }).to(equal(["onMessageShown", "onMessagesChanged", "onActionClicked", "onHeightUpdate", "onNoMessageFound"]))
            expect(events[0]["index"] as? Int).to(equal(1))
            expect(events[0]["count"] as? Int).to(equal(3))
            expect((events[0]["contentBlock"] as? [String: Any])?["id"] as? String).to(equal("abc123"))
            expect((events[1]["contentBlocks"] as? [[String: Any]])?.count).to(equal(2))
            expect((events[2]["action"] as? [String: Any])?["url"] as? String).to(equal("https://google.com"))
            expect(events[3]["height"] as? Int).to(equal(240))
            expect(callback.overrideDefaultBehavior).to(beTrue())
            expect(callback.trackActions).to(beFalse())
        }

        it("GetInAppContentBlocksCarousel returns a carousel container") {
            let result = BloomreachSdkIOS.instance.getInAppContentBlocksCarousel(
                params: ["placeholderId": "carousel1", "maxMessagesCount": 5, "scrollDelay": 10.0]
            ) { _ in }
            expect(result.success).to(beTrue())
            expect(result.data is MauiContentBlockCarouselContainer).to(beTrue())
            let missing = BloomreachSdkIOS.instance.getInAppContentBlocksCarousel(params: [:]) { _ in }
            expect(missing.success).to(beFalse())
        }

        it("GetInAppContentBlocksPlaceholder_onActionClicked") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.behaviourCallback.onActionClicked(
                placeholderId: "placeholder1",
                contentBlock: InAppContentBlockTests.createContentBlock(),
                action: InAppContentBlockTests.createContentBlockAction()
            )
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onActionClicked").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("GetInAppContentBlocksPlaceholder_onCloseClicked") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.behaviourCallback.onCloseClicked(
                placeholderId: "placeholder1",
                contentBlock: InAppContentBlockTests.createContentBlock()
            )
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onCloseClicked").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("GetInAppContentBlocksPlaceholder_onContentReady") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.contentReadyCompletion?(true)
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onContentReady").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("GetInAppContentBlocksPlaceholder_onError") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.behaviourCallback.onError(
                placeholderId: "placeholder1",
                contentBlock: InAppContentBlockTests.createContentBlock(),
                errorMessage: "Error occurs"
            )
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onError").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("GetInAppContentBlocksPlaceholder_onHeightUpdate") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.heightCompletion?(20)
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onHeightUpdate").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("GetInAppContentBlocksPlaceholder_onMessageShown") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.behaviourCallback.onMessageShown(
                placeholderId: "placeholder1",
                contentBlock: InAppContentBlockTests.createContentBlock()
            )
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onMessageShown").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("GetInAppContentBlocksPlaceholder_onNoMessageFound") {
            // StaticInAppContentBlockView is created directly without SDK API
            var capturedAsyncResult: MethodResult?
            let result = BloomreachSdkIOS.instance.invokeAsyncMethodForUI(
                method: "GetInAppContentBlocksPlaceholder",
                params: TestUtils.readTestFile("GetInAppContentBlocksPlaceholder_invokeDefaultFalse")
            ) { asyncResult in
                capturedAsyncResult = asyncResult
            }
            expect(result.success).to(beTrue())
            expect(result.data).toNot(beNil())
            let placeholderView = result.data as! StaticInAppContentBlockView
            placeholderView.behaviourCallback.onNoMessageFound(
                placeholderId: "placeholder1"
            )
            expect(capturedAsyncResult).toNot(beNil())
            expect(capturedAsyncResult?.success).to(equal(true))
            let capturedAsyncResultMap = capturedAsyncResult?.data.json
            let expectedResultMap = TestUtils.readTestFile("In_App_CB_onNoMessageFound").json
            expect(capturedAsyncResultMap).toNot(beNil())
            expect(expectedResultMap).toNot(beNil())
            expect(NSDictionary(dictionary: capturedAsyncResultMap!)).to(equal(NSDictionary(dictionary: expectedResultMap)))
        }

        it("TrackInAppContentBlockClick") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockClick",
                params: TestUtils.readTestFile("TrackInAppContentBlockClick")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockClick")
            expect(result.success).to(beTrue())
            // placeholderId, action, message
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockClick")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedAction = capturedParams[1] as! InAppContentBlockAction
            expect(capturedAction.name).to(equal("Action name"))
            expect(capturedAction.url).to(equal("https://google.com"))
            expect(capturedAction.type).to(equal(InAppContentBlockActionType.browser))
            let capturedBlock = capturedParams[2] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
        }

        it("TrackInAppContentBlockClickWithoutTrackingConsent") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockClickWithoutTrackingConsent",
                params: TestUtils.readTestFile("TrackInAppContentBlockClick")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockClickWithoutTrackingConsent")
            expect(result.success).to(beTrue())
            // placeholderId, action, message
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockClickWithoutTrackingConsent")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedAction = capturedParams[1] as! InAppContentBlockAction
            expect(capturedAction.name).to(equal("Action name"))
            expect(capturedAction.url).to(equal("https://google.com"))
            expect(capturedAction.type).to(equal(InAppContentBlockActionType.browser))
            let capturedBlock = capturedParams[2] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
        }

        it("TrackInAppContentBlockClose") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockClose",
                params: TestUtils.readTestFile("TrackInAppContentBlockClose")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockClose")
            expect(result.success).to(beTrue())
            // placeholderId, message
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockClose")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedBlock = capturedParams[1] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
        }

        it("TrackInAppContentBlockCloseWithoutTrackingConsent") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockCloseWithoutTrackingConsent",
                params: TestUtils.readTestFile("TrackInAppContentBlockClose")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockCloseWithoutTrackingConsent")
            expect(result.success).to(beTrue())
            // placeholderId, message
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockCloseWithoutTrackingConsent")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedBlock = capturedParams[1] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
        }

        it("TrackInAppContentBlockError") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockError",
                params: TestUtils.readTestFile("TrackInAppContentBlockError")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockError")
            expect(result.success).to(beTrue())
            // placeholderId, message, errorMessage
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockError")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedBlock = capturedParams[1] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
            let capturedErrorMessage = capturedParams[2] as! String
            expect(capturedErrorMessage).to(equal("Something went wrong"))
        }

        it("TrackInAppContentBlockErrorWithoutTrackingConsent") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockErrorWithoutTrackingConsent",
                params: TestUtils.readTestFile("TrackInAppContentBlockError")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockErrorWithoutTrackingConsent")
            expect(result.success).to(beTrue())
            // placeholderId, message, errorMessage
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockErrorWithoutTrackingConsent")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedBlock = capturedParams[1] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
            let capturedErrorMessage = capturedParams[2] as! String
            expect(capturedErrorMessage).to(equal("Something went wrong"))
        }

        it("TrackInAppContentBlockShown") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockShown",
                params: TestUtils.readTestFile("TrackInAppContentBlockShown")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockShown")
            expect(result.success).to(beTrue())
            // placeholderId, message
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockShown")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedBlock = capturedParams[1] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
        }

        it("TrackInAppContentBlockShownWithoutTrackingConsent") {
            let result = BloomreachSdkIOS.instance.invokeMethod(
                method: "TrackInAppContentBlockShownWithoutTrackingConsent",
                params: TestUtils.readTestFile("TrackInAppContentBlockShown")
            )
            exponeaMock.verifyMethodCalled("trackInAppContentBlockShownWithoutTrackingConsent")
            expect(result.success).to(beTrue())
            // placeholderId, message
            let capturedParams = exponeaMock.getCapturedParams("trackInAppContentBlockShownWithoutTrackingConsent")
            let capturedPlaceholderId = capturedParams[0] as! String
            expect(capturedPlaceholderId).to(equal("placeholder1"))
            let capturedBlock = capturedParams[1] as! InAppContentBlockResponse
            expect(capturedBlock.id).to(equal("abc123"))
            expect(capturedBlock.name).to(equal("Test CB"))
            expect(capturedBlock.dateFilter.mauiJson["enabled"] as? Bool).to(equal(true))
            expect(capturedBlock.dateFilter.mauiJson["fromDate"] as? Int).to(equal(100))
            expect(capturedBlock.dateFilter.mauiJson["toDate"] as? Int).to(equal(200))
            expect(capturedBlock.frequency).to(equal(InAppContentBlocksFrequency.always))
            expect(capturedBlock.loadPriority).to(equal(100))
            expect(capturedBlock.trackingConsentCategory).to(equal("Other"))
            expect(capturedBlock.placeholders.count).to(equal(2))
            expect(capturedBlock.placeholders[0]).to(equal("placeholder1"))
            expect(capturedBlock.placeholders[1]).to(equal("placeholder2"))
            expect(capturedBlock.content).to(beNil())
            expect(capturedBlock.contentType).to(beNil())
            let capturedPersonalized = capturedBlock.personalizedMessage
            expect(capturedPersonalized).toNot(beNil())
            expect(capturedPersonalized?.id).to(equal("abc123"))
            expect(capturedPersonalized?.content).toNot(beNil())
            expect(capturedPersonalized?.content?.html).to(equal("<html><body>Minimal</body></html>"))
            expect(capturedPersonalized?.status).to(equal(InAppContentBlocksStatus.ok))
            expect(capturedPersonalized?.ttlSeconds).to(equal(2000))
            expect(capturedPersonalized?.hasTrackingConsent).to(equal(true))
            expect(capturedPersonalized?.variantId).to(equal(10))
            expect(capturedPersonalized?.variantName).to(equal("Variant A"))
            expect(capturedPersonalized?.contentType).to(equal(InAppContentBlockContentType.html))
        }
    }

    private static func createContentBlock() -> InAppContentBlockResponse {
        // the date filter goes through the MAUI map like real data: the native SDK decodes the server's
        // number with the default (reference date) strategy and the bridge passes the same number on
        var contentBlock = InAppContentBlockResponse(
            id: "abc123",
            name: "Test CB",
            dateFilter: InAppContentBlockResponse.DateFilter.parse(mauiDataMap: [
                "enabled": true,
                "fromDate": 100,
                "toDate": 200
            ])!,
            frequency: .always,
            placeholders: ["placeholder1", "placeholder2"],
            tags: [],
            loadPriority: 100,
            content: nil,
            personalized: PersonalizedInAppContentBlockResponse.parse(mauiDataMap: [
                "id": "abc123",
                "consentCategoryTracking": "Other",
                "status": "Ok",
                "ttlSeconds": 2000,
                "hasTrackingConsent": true,
                "variantId": 10,
                "variantName": "Variant A",
                "contentType": "Html",
                "content": [
                    "html": "<html><body>Minimal</body></html>"
                ]
            ])
        )
        contentBlock.trackingConsentCategory = "Other"
        return contentBlock
    }

    private static func createContentBlockAction() -> InAppContentBlockAction {
        return InAppContentBlockAction(
            name: "Test action",
            url: "https://google.com",
            type: .deeplink
        )
    }
}
