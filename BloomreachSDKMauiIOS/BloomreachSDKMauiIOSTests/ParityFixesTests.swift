//
//  ParityFixesTests.swift
//  BloomreachSDKMauiIOSTests
//

import Foundation
import Nimble
import Quick
import ExponeaSDK

@testable import BloomreachSDKMauiIOS

class ParityFixesTests: QuickSpec {

    override func spec() {

        let projectConfig: [String: Any] = [
            "projectToken": "projToken",
            "authorization": "authToken",
            "baseUrl": "https://url.com"
        ]

        describe("configure") {
            it("leaves unset options to native defaults") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.configure(data: projectConfig)
                expect(result.success).to(beTrue())
                let configuration = mock.calls.first(where: { $0.name == "configure" })?.params[0] as? ExponeaSDK.Configuration
                expect(configuration?.automaticSessionTracking).to(beTrue())
                expect(configuration?.sessionTimeout).to(equal(Constants.Session.defaultTimeout))
                expect(configuration?.flushEventMaxRetries).to(equal(Constants.Session.maxRetries))
                expect(configuration?.automaticPushNotificationTracking).to(beFalse())
                expect(configuration?.appGroup).to(beNil())
            }

            it("applies route map, default properties and identity") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                var data = projectConfig
                data["projectRouteMap"] = ["payment": [["projectToken": "other", "authorization": "otherAuth"]]]
                data["defaultProperties"] = ["source": "maui", "count": 2]
                data["customerIdentity"] = ["customerIds": ["registered": "john"], "sdkAuthToken": "jwt"]
                let result = BloomreachSdkIOS.instance.configure(data: data)
                expect(result.success).to(beTrue())
                let call = mock.calls.first(where: { $0.name == "configure" })
                let configuration = call?.params[0] as? ExponeaSDK.Configuration
                expect(configuration?.projectMapping?[.payment]?.first?.projectToken).to(equal("other"))
                expect(configuration?.defaultProperties?["source"] as? String).to(equal("maui"))
                let identity = call?.params[1] as? CustomerIdentity
                expect(identity?.customerIds["registered"]).to(equal("john"))
                expect(identity?.jwtToken).to(equal("jwt"))
                expect(mock.pushNotificationsDelegateValue === MauiPushNotificationDelegate.shared).to(beTrue())
            }

            it("fails without authorization or on unknown route map event") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                expect(BloomreachSdkIOS.instance.configure(data: ["projectToken": "projToken"]).success).to(beFalse())
                var data = projectConfig
                data["projectRouteMap"] = ["unknown_event": [projectConfig]]
                expect(BloomreachSdkIOS.instance.configure(data: data).success).to(beFalse())
            }

            it("fails when already configured or not initialized") {
                let configured = MockExponea()
                configured.isConfiguredValue = true
                BloomreachSdkIOS.instance.setupExponeaSDK(type: configured)
                expect(BloomreachSdkIOS.instance.configure(data: projectConfig).success).to(beFalse())
                let failing = MockExponea()
                failing.configureSucceeds = false
                BloomreachSdkIOS.instance.setupExponeaSDK(type: failing)
                expect(BloomreachSdkIOS.instance.configure(data: projectConfig).success).to(beFalse())
            }
        }

        describe("anonymize") {
            it("switches project without mapping") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.anonymize(data: ["project": projectConfig])
                expect(result.success).to(beTrue())
                let call = mock.calls.first(where: { $0.name == "anonymizeIntegration" })
                expect((call?.params[0] as? ExponeaProject)?.projectToken).to(equal("projToken"))
                expect(call?.params[1] as? [EventType: [ExponeaProject]]).to(beNil())
            }

            it("switches to a stream") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.anonymize(data: ["stream": ["streamId": "stream-1"]])
                expect(result.success).to(beTrue())
                let call = mock.calls.first(where: { $0.name == "anonymizeIntegration" })
                expect((call?.params[0] as? ExponeaIntegration)?.streamId).to(equal("stream-1"))
            }

            it("rejects unknown event type in mapping") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.anonymize(data: [
                    "project": projectConfig,
                    "projectMapping": ["nonsense": [projectConfig]]
                ])
                expect(result.success).to(beFalse())
            }

            it("uses the SDK default base URL for integrations without one, like the native SDKs") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                expect(BloomreachSdkIOS.instance.configure(data: projectConfig).success).to(beTrue())
                expect(BloomreachSdkIOS.instance.anonymize(data: ["stream": ["streamId": "stream-1"]]).success).to(beTrue())
                expect(BloomreachSdkIOS.instance.anonymize(data: [
                    "project": ["projectToken": "otherToken", "authorization": "otherAuth"]
                ]).success).to(beTrue())
                let integrations = mock.calls.filter { $0.name == "anonymizeIntegration" }.map { $0.params[0] }
                expect((integrations.first as? ExponeaIntegration)?.baseUrl).to(equal("https://api.exponea.com"))
                expect((integrations.last as? ExponeaProject)?.baseUrl).to(equal("https://api.exponea.com"))
            }

            it("switches to a stream with the given base URL") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.anonymize(data: [
                    "stream": ["streamId": "stream-1", "baseUrl": "https://stream.example.com"]
                ])
                expect(result.success).to(beTrue())
                let call = mock.calls.first(where: { $0.name == "anonymizeIntegration" })
                expect((call?.params[0] as? ExponeaIntegration)?.baseUrl).to(equal("https://stream.example.com"))
            }

            it("without parameters keeps current integration") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                _ = BloomreachSdkIOS.instance.anonymize(data: [:])
                expect(mock.calls.contains(where: { $0.name == "anonymize" })).to(beTrue())
            }
        }

        describe("flush") {
            // Starts flushData with fast retries; the returned closure reads every completion, collected on the main queue.
            func flush(_ mock: MockExponea, waitingUpTo wait: TimeInterval) -> () -> [MethodResult] {
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                var results: [MethodResult] = []
                BloomreachSdkIOS.instance.flushData(deadline: Date().addingTimeInterval(wait), pollInterval: 0.01) { result in
                    DispatchQueue.main.async { results.append(result) }
                }
                return { results }
            }

            func flushCalls(_ mock: MockExponea) -> Int {
                mock.calls.filter { $0.name == "flushData:completion" }.count
            }

            it("waits for a flush that is already running and completes once") {
                let mock = MockExponea()
                mock.flushResults = [.flushAlreadyInProgress, .flushAlreadyInProgress, .success(3)]
                let results = flush(mock, waitingUpTo: 5)
                expect(results().count).toEventually(equal(1))
                expect(results().count).toNever(beGreaterThan(1), until: .milliseconds(200))
                expect(results().first?.success).to(beTrue())
                expect(flushCalls(mock)).to(equal(3))
            }

            it("fails once when the running flush outlasts the wait") {
                let mock = MockExponea()
                mock.flushResults = Array(repeating: .flushAlreadyInProgress, count: 1000)
                let results = flush(mock, waitingUpTo: 0.1)
                expect(results().count).toEventually(equal(1))
                expect(results().count).toNever(beGreaterThan(1), until: .milliseconds(200))
                expect(results().first?.success).to(beFalse())
                expect(results().first?.error).to(equal("Flush already in progress"))
                expect(flushCalls(mock)).to(beGreaterThan(1))
            }

            it("does not retry a flush that failed for another reason") {
                let offline = MockExponea()
                offline.flushResults = [.noInternetConnection]
                let offlineResults = flush(offline, waitingUpTo: 5)
                expect(offlineResults().count).toEventually(equal(1))
                expect(offlineResults().first?.error).to(equal("No internet connection"))

                let failing = MockExponea()
                failing.flushResults = [.error(NSError(domain: "test", code: 1))]
                let failingResults = flush(failing, waitingUpTo: 5)
                expect(failingResults().count).toEventually(equal(1))
                expect(failingResults().first?.error).to(beginWith("Flush error"))

                expect(offlineResults().count + failingResults().count).toNever(beGreaterThan(2), until: .milliseconds(200))
                expect(flushCalls(offline)).to(equal(1))
                expect(flushCalls(failing)).to(equal(1))
            }
        }

        describe("session timeout") {
            it("keeps fractions of a second") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.parse(method: "SetSessionTimeout", params: "1500")
                expect(result.success).to(beTrue())
                let tracking = MockExponea.sessionTracking(
                    mock.calls.first(where: { $0.name == "setAutomaticSessionTracking" })?.params[0] as Any?
                )
                expect(tracking?.enabled).to(beTrue())
                expect(tracking?.timeout).to(equal(1.5))
            }

            it("automatic session tracking keeps the configured timeout") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                var data = projectConfig
                data["sessionTimeout"] = 25.5
                expect(BloomreachSdkIOS.instance.configure(data: data).success).to(beTrue())
                expect(BloomreachSdkIOS.instance.setAutomaticSessionTracking(value: true).success).to(beTrue())
                expect(BloomreachSdkIOS.instance.setAutomaticSessionTracking(value: false).success).to(beTrue())
                let recorded = mock.calls.filter { $0.name == "setAutomaticSessionTracking" }.map {
                    MockExponea.sessionTracking($0.params[0] as Any?)
                }
                expect(recorded.count).to(equal(2))
                expect(recorded.first??.enabled).to(beTrue())
                expect(recorded.first??.timeout).to(equal(25.5))
                expect(recorded.last??.enabled).to(beFalse())
            }
        }

        describe("push opened") {
            it("handles a push opened without tracking consent") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                let result = BloomreachSdkIOS.instance.parse(
                    method: "HandlePushNotificationOpenedWithoutTrackingConsent",
                    params: TestUtils.readTestFile("HandlePushNotificationOpenedWithoutTrackingConsent")
                )
                expect(result.success).to(beTrue())
                let call = mock.calls.first(where: { $0.name == "handlePushNotificationOpenedWithoutTrackingConsent" })
                expect((call?.params[0] as? [AnyHashable: Any])?["prop1"] as? String).to(equal("val1"))
                expect(call?.params[1] as? String).to(equal("https://google.com"))
            }
        }

        describe("push callbacks") {
            it("delivers opened and silent pushes to separate callbacks, buffering until registered") {
                let delegate = MauiPushNotificationDelegate.shared
                delegate.setOpenedCompletion(nil)
                delegate.setReceivedCompletion(nil)
                delegate.pushNotificationOpened(with: .browser, value: "https://example.com", extraData: ["campaign": "demo"])
                delegate.silentPushNotificationReceived(extraData: ["silent": true])

                var opened: [String] = []
                var received: [String] = []
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                BloomreachSdkIOS.instance.setOpenedPushCallback { opened.append($0.data) }
                BloomreachSdkIOS.instance.setReceivedPushCallback { received.append($0.data) }
                expect(mock.pushNotificationsDelegateValue === delegate).to(beTrue())
                expect(opened.count).to(equal(1))
                expect(received.count).to(equal(1))
                let payload = try? JSONSerialization.jsonObject(with: Data(opened[0].utf8)) as? [String: Any]
                expect(payload?["actionType"] as? String).to(equal("web"))
                expect(payload?["url"] as? String).to(equal("https://example.com"))
                expect((payload?["attributes"] as? [String: Any])?["campaign"] as? String).to(equal("demo"))

                delegate.pushNotificationOpened(with: .openApp, value: nil, extraData: nil)
                expect(opened.count).to(equal(2))
                expect(received.count).to(equal(1))
                delegate.setOpenedCompletion(nil)
                delegate.setReceivedCompletion(nil)
            }
        }

        describe("async dispatch") {
            it("completes unsupported methods") {
                var result: MethodResult?
                BloomreachSdkIOS.instance.parseAsync(method: "NotExistingMethod", params: nil) { result = $0 }
                expect(result?.success).to(beFalse())
            }
        }

        describe("in-app message callback") {
            it("forwards shown, action, close and error with a type") {
                var events: [[String: Any]] = []
                let delegate = InAppMessageActionDelegateObject(overrideDefaultBehavior: true, trackActions: false) {
                    let json = try? JSONSerialization.jsonObject(with: Data($0.data.utf8)) as? [String: Any]
                    events.append(json ?? [:])
                }
                let message = InAppMessage(mauiDataMap: ["id": "msg", "name": "Name", "variantId": 1])
                delegate.inAppMessageShown(message: message)
                delegate.inAppMessageClickAction(message: message, button: try! JSONDecoder().decode(
                    InAppMessageButton.self, from: Data(#"{"text":"OK","url":"https://x"}"#.utf8)
                ))
                delegate.inAppMessageCloseAction(message: message, button: nil, interaction: false)
                delegate.inAppMessageError(message: nil, errorMessage: "boom")
                expect(events.map { $0["type"] as? String }).to(equal(["show", "action", "close", "error"]))
                expect(events[1]["buttonLink"] as? String).to(equal("https://x"))
                expect(events[2]["isUserInteraction"] as? Bool).to(beFalse())
                expect(events[3]["errorMessage"] as? String).to(equal("boom"))
                expect(events[3]["message"]).to(beNil())
            }

            it("remove restores SDK default handling") {
                let mock = MockExponea()
                BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
                _ = BloomreachSdkIOS.instance.parse(method: "RemoveInAppMessageCallback", params: nil)
                expect(mock.inAppMessagesDelegateValue.overrideDefaultBehavior).to(beFalse())
                expect(mock.inAppMessagesDelegateValue.trackActions).to(beTrue())
            }
        }

        describe("carousel selector") {
            it("stores .NET answers until the carousel takes them") {
                let result = BloomreachSdkIOS.instance.parse(
                    method: "ContentBlockCarouselSelectorResponse",
                    params: #"{"requestId":"req-1","ids":["b","a"]}"#
                )
                expect(result.success).to(beTrue())
                expect(MauiCarouselSelectorResponses.shared.take(requestId: "req-1")).to(equal(["b", "a"]))
                expect(MauiCarouselSelectorResponses.shared.take(requestId: "req-1")).to(beNil())
            }

            it("creates a carousel with custom filter and sort hooks") {
                let view = BloomreachSdkIOS.instance.getInAppContentBlocksCarousel(
                    params: ["placeholderId": "carousel1", "customFilter": true, "customSort": false]
                ) { _ in }.data as? MauiContentBlockCarouselContainer
                let carousel = view?.carousel as? MauiCarouselInAppContentBlockView
                expect(carousel?.customFilter).to(beTrue())
                expect(carousel?.customSort).to(beFalse())
            }
        }

        describe("in-app message parsing") {
            it("reads tracking consent sent by MAUI") {
                BloomreachSdkIOS.instance.setupExponeaSDK(type: MockExponea())
                let message: [String: Any] = ["id": "id", "name": "name", "variantId": 1, "rawHasTrackingConsent": false]
                _ = BloomreachSdkIOS.instance.trackInAppMessageClick(data: [
                    "message": message.jsonData as Any,
                    "buttonText": "OK",
                    "buttonLink": "https://example.com"
                ])
                let exponea = BloomreachSdkIOS.instance.exponeaSDK as! MockExponea
                let msg = exponea.calls.first(where: { $0.name == "trackInAppMessageClick" })?.params[0] as? InAppMessage
                expect(msg?.hasTrackingConsent).to(beFalse())
            }
        }
    }
}
