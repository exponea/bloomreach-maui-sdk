//
//  BloomreachSDKMauiIOSTests.swift
//  BloomreachSDKMauiIOSTests
//
//  Created by Ankmara on 30.08.2023.
//

import XCTest
import Foundation
import Nimble
import Quick
import UIKit
import UserNotifications
import ExponeaSDK
import ExponeaSDK_Notifications

@testable import BloomreachSDKMauiIOS

class BloomreachSDKMauiIOSTests: QuickSpec {

    override  func spec() {

        it("assert bool - true") {
            let data: [String: Any] = ["isOk": true]
            let isOk: Bool = .assertValueFromDict(data: data, key: "isOk")
            expect(isOk).to(beTrue())
        }

        it("assert bool - false") {
            let data: [String: Any] = ["isOk": ""]
            let isOk: Bool = .assertValueFromDict(data: data, key: "isOk")
            expect(isOk).to(beFalse())
        }

        it("array json") {
            let array: [String] = [
                "key1",
                "key2",
                "key3"
            ]
            let json = array.json
            let result = json?.contains("key1") == true && json?.contains("key2") == true && json?.contains("key3") == true
            expect(result).to(beTrue())
        }

        // Pending: ExponeaSDK 5.x calls UNUserNotificationCenter.current() during configure, which asserts in unhosted tests.
        // Re-enable once the test target runs inside a host app.
        xit("should setup simplest configuration") {
            let exponea = Exponea.shared
            let configData: [String: Any] = TestUtils.readTestFileConf("Configure_Configuration_Variant_1")
            BloomreachSdkIOS.instance.setupExponeaSDK(type: exponea)
            let success = BloomreachSdkIOS.instance.configure(data: configData).success
            expect(success).to(beTrue())
            expect(exponea.configuration!.projectToken).to(equal("projToken"))
            expect(exponea.configuration!.baseUrl).to(equal("https://url.com"))
            expect(exponea.configuration!.defaultProperties).to(beNil())
            expect(exponea.configuration!.automaticPushNotificationTracking).to(equal(true))
            expect(exponea.configuration!.tokenTrackFrequency).to(equal(.daily))
            guard case .immediate = exponea.flushingMode else {
                XCTFail("Incorect flushing mode")
                return
            }
        }

        // Pending: ExponeaSDK 5.x calls UNUserNotificationCenter.current() during configure, which asserts in unhosted tests.
        // Re-enable once the test target runs inside a host app.
        xit("setDefaultProperties") {
            let exponea = Exponea.shared
            let configData: [String: Any] = [
                "appGroup": "appGroup",
                "allowDefaultCustomerProperties": true,
                "automaticPushNotificationTracking": true,
                "automaticSessionTracking": true,
                "baseUrl": "https://api.exponea.com",
                "flushEventMaxRetries": 20,
                "projectToken": "projectToken",
                "requirePushAuthorization": false,
                "sessionTimeout": 10,
                "token": "token",
                "tokenTrackFrequency": "daily"
            ]
            let success = BloomreachSdkIOS.instance.configure(data: configData).success
            expect(success).to(beTrue())
            let isSuccess = BloomreachSdkIOS.instance.setDefaultProperties(data: [
                "prop1": "value1",
                "prop2": "value2"
            ]).success
            Exponea.shared.configuration?.saveToUserDefaults()
            expect(isSuccess).to(beTrue())
            let savedProps = Exponea.shared.configuration?.defaultProperties ?? [:]
            expect(savedProps["prop1"] as? String).to(equal("value1"))
        }

        it("flushing") {
            let success = BloomreachSdkIOS.instance.setFlushMode(value: "manual").success
            expect(success).to(beTrue())
            let flushValue = BloomreachSdkIOS.instance.getFlushMode().data
            expect(flushValue).to(equal("manual"))
        }

        // Pending: ExponeaSDK 5.x calls UNUserNotificationCenter.current() during configure, which asserts in unhosted tests.
        // Re-enable once the test target runs inside a host app.
        xit("session tracking") {
            BloomreachSdkIOS.instance.setupExponeaSDK(type: Exponea.shared)
            let configData: [String: Any] = [
                "appGroup": "appGroup",
                "allowDefaultCustomerProperties": true,
                "automaticPushNotificationTracking": true,
                "automaticSessionTracking": true,
                "baseUrl": "https://api.exponea.com",
                "flushEventMaxRetries": 20,
                "projectToken": "projectToken",
                "requirePushAuthorization": false,
                "sessionTimeout": 10,
                "token": "token",
                "tokenTrackFrequency": "daily"
            ]
            _ = BloomreachSdkIOS.instance.configure(data: configData)
            let successSet = BloomreachSdkIOS.instance.setAutomaticSessionTracking(value: true).success
            expect(successSet).to(beTrue())
            let isAutomatic = Exponea.shared.configuration?.automaticSessionTracking == true
            expect(isAutomatic).to(beTrue())
        }

        it("log level") {
            let success = BloomreachSdkIOS.instance.setLogLevel(level: "error").success
            expect(success).to(beTrue())
        }

        // Pending: ExponeaSDK 5.x calls UNUserNotificationCenter.current() during configure, which asserts in unhosted tests.
        // Re-enable once the test target runs inside a host app.
        xit("timeout") {
            let configData: [String: Any] = [
                "appGroup": "appGroup",
                "allowDefaultCustomerProperties": true,
                "automaticPushNotificationTracking": true,
                "automaticSessionTracking": true,
                "baseUrl": "https://api.exponea.com",
                "flushEventMaxRetries": 20,
                "projectToken": "projectToken",
                "requirePushAuthorization": false,
                "sessionTimeout": 10,
                "token": "token",
                "tokenTrackFrequency": "daily"
            ]
            _ = BloomreachSdkIOS.instance.configure(data: configData)
            if let value = Exponea.shared.configuration?.sessionTimeout {
                expect(value).to(equal(10))
            }
        }

        it("save mode") {
            BloomreachSdkIOS.instance.setupExponeaSDK(type: Exponea.shared)
            let success = BloomreachSdkIOS.instance.setSafeMode(value: true).success
            expect(success).to(beTrue())
            expect(Exponea.shared.safeModeEnabled).to(beTrue())
        }

        it("Should not crash tracking payment") {
            let exponea = Exponea.shared
            expect { exponea.trackPayment(properties: [:], timestamp: nil) }.toNot( throwError() )
        }

        it("Should not crash tracking event") {
            let exponea = Exponea.shared
            expect { exponea.trackEvent(properties: [:], timestamp: nil, eventType: nil) }.toNot( throwError() )
        }

        it("Should not crash tracking session") {
            let exponea = Exponea.shared
            expect(exponea.trackSessionStart()).toNot( throwError() )
            expect(exponea.trackSessionEnd()).toNot( throwError() )
        }

        it("InAppMessageActionDelegateObject") {
            var data: [String: Any] = [:]
            data["id"] = "id"
            data["isHtml"] = true
            data["variantId"] = 1
            let message: InAppMessage = .init(mauiDataMap: data)
            expect(message.id).to(equal("id"))
            expect(message.isHtml).to(beTrue())
            expect(message.variantId).to(equal(1))
        }

        it("InAppMessageActionDelegateObject") {
            var exponeaMock = MockExponea()
            BloomreachSdkIOS.instance.setupExponeaSDK(type: exponeaMock)
            let data: [String: Any] = [
                "overrideDefaultBehavior": true,
                "trackActions": false
            ]
            BloomreachSdkIOS.instance.setInAppMessageActionCallback(data: data) { _ in }
            expect(exponeaMock.inAppMessagesDelegate.overrideDefaultBehavior).to(beTrue())
            expect(exponeaMock.inAppMessagesDelegate.trackActions).to(beFalse())
        }

        it("StopIntegration when configured") {
            let mock = MockExponea()
            mock.isConfiguredValue = true
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var result: MethodResult?
            BloomreachSdkIOS.instance.stopIntegration { result = $0 }
            expect(mock.calls.contains(where: { $0.name == "stopIntegration" })).to(beTrue())
            expect(result?.success).to(beTrue())
            expect(result?.data).to(equal("true"))
        }

        it("StopIntegration when not configured") {
            let mock = MockExponea()
            mock.isConfiguredValue = false
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var result: MethodResult?
            BloomreachSdkIOS.instance.stopIntegration { result = $0 }
            expect(mock.calls.contains(where: { $0.name == "stopIntegration" })).to(beFalse())
            expect(result?.success).to(beFalse())
            expect(result?.data).to(equal("false"))
        }

        it("ClearLocalCustomerData when stopped") {
            let mock = MockExponea()
            mock.isConfiguredValue = false
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            let result = BloomreachSdkIOS.instance.clearLocalCustomerData(appGroup: "group.test")
            expect(result.success).to(beTrue())
            let call = mock.calls.first(where: { $0.name == "clearLocalCustomerData" })
            expect(call?.params[0] as? String).to(equal("group.test"))
        }

        it("ClearLocalCustomerData rejected while running or without app group") {
            let mock = MockExponea()
            mock.isConfiguredValue = true
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            expect(BloomreachSdkIOS.instance.clearLocalCustomerData(appGroup: "group.test").success).to(beFalse())
            mock.isConfiguredValue = false
            expect(BloomreachSdkIOS.instance.clearLocalCustomerData(appGroup: nil).success).to(beFalse())
            expect(mock.calls.contains(where: { $0.name == "clearLocalCustomerData" })).to(beFalse())
        }

        it("GetSegments returns segments") {
            let mock = MockExponea()
            mock.isConfiguredValue = true
            mock.segmentsResponse = try! JSONDecoder().decode(
                [SegmentDTO].self,
                from: Data(#"[{"id":"1","segmentation_id":"seg_1"}]"#.utf8)
            )
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var result: MethodResult?
            BloomreachSdkIOS.instance.getSegments(data: ["exposingCategory": "discovery", "force": true]) { result = $0 }
            let call = mock.calls.first(where: { $0.name == "getSegments" })
            expect(call?.params[0] as? Bool).to(beTrue())
            expect(call?.params[1] as? SegmentCategory).to(equal(SegmentCategory.discovery()))
            expect(result?.success).to(beTrue())
            let parsed = try? JSONSerialization.jsonObject(with: result!.data.data(using: .utf8)!) as? [[String: String]]
            expect(parsed).to(equal([["id": "1", "segmentation_id": "seg_1"]]))
        }

        it("GetSegments when not configured") {
            let mock = MockExponea()
            mock.isConfiguredValue = false
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var result: MethodResult?
            BloomreachSdkIOS.instance.getSegments(data: ["exposingCategory": "discovery"]) { result = $0 }
            expect(result?.success).to(beFalse())
            expect(mock.calls.contains(where: { $0.name == "getSegments" })).to(beFalse())
        }

        it("Segmentation callback register and unregister") {
            SegmentationRegistry.shared.releaseAll()
            BloomreachSdkIOS.instance.setupExponeaSDK(type: MockExponea())
            BloomreachSdkIOS.instance.registerSegmentationDataCallback(
                data: ["callbackId": "cb1", "exposingCategory": "content", "includeFirstLoad": false]
            ) { _ in }
            BloomreachSdkIOS.instance.registerSegmentationDataCallback(
                data: ["callbackId": "cb1", "exposingCategory": "content"]
            ) { _ in }
            expect(SegmentationRegistry.shared.count).to(equal(1))
            expect(BloomreachSdkIOS.instance.unregisterSegmentationDataCallback(callbackId: "cb1").success).to(beTrue())
            expect(SegmentationRegistry.shared.count).to(equal(0))
        }

        it("Logger callback forwards lines with level") {
            let previousLevel = Exponea.logger.logLevel
            Exponea.logger.logLevel = .verbose
            var entries: [[String: String]] = []
            BloomreachSdkIOS.instance.registerLoggerCallback { result in
                if let data = result.data.data(using: .utf8),
                   let entry = try? JSONSerialization.jsonObject(with: data) as? [String: String] {
                    entries.append(entry)
                }
            }
            Exponea.logger.log(.error, message: "maui-logger-test-error")
            Exponea.logger.log(.warning, message: "maui-logger-test-warning")
            expect(entries.first(where: { $0["message"]?.contains("maui-logger-test-error") == true })?["level"]).to(equal("error"))
            expect(entries.first(where: { $0["message"]?.contains("maui-logger-test-warning") == true })?["level"]).to(equal("warning"))
            expect(BloomreachSdkIOS.instance.unregisterLoggerCallback().success).to(beTrue())
            expect(LoggerBridge.shared.isRegistered).to(beFalse())
            let countAfterUnregister = entries.count
            Exponea.logger.log(.error, message: "maui-logger-test-after")
            expect(entries.count).to(equal(countAfterUnregister))
            Exponea.logger.logLevel = previousLevel
        }

        it("Logger level parsing") {
            expect(LoggerBridge.level(of: "x [EXP-iOS] ❗️ ERROR [F]:1 f: m")).to(equal("error"))
            expect(LoggerBridge.level(of: "x [EXP-iOS] ⚠️ WARNING [F]:1 f: m")).to(equal("warning"))
            expect(LoggerBridge.level(of: "x [EXP-iOS] ℹ️ VERBOSE [F]:1 f: m")).to(equal("verbose"))
            expect(LoggerBridge.level(of: "⚙️ Starting ExponeaSDK")).to(equal("info"))
        }

        it("IdentifyCustomer with SDK auth token uses CustomerIdentity") {
            let mock = MockExponea()
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            _ = BloomreachSdkIOS.instance.identifyCustomer(data: [
                "customerIds": ["registered": "john"],
                "properties": [:],
                "sdkAuthToken": "jwt-1"
            ])
            let call = mock.calls.first(where: { $0.name == "identifyCustomerWithContext" })
            let identity = call?.params[0] as? CustomerIdentity
            expect(identity?.customerIds).to(equal(["registered": "john"]))
            expect(identity?.jwtToken).to(equal("jwt-1"))
            expect(mock.calls.contains(where: { $0.name == "identifyCustomer" })).to(beFalse())
        }

        it("SetSdkAuthToken") {
            let mock = MockExponea()
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            expect(BloomreachSdkIOS.instance.setSdkAuthToken(token: "jwt-2").success).to(beTrue())
            expect(mock.calls.first(where: { $0.name == "setSdkAuthToken" })?.params[0] as? String).to(equal("jwt-2"))
            expect(BloomreachSdkIOS.instance.setSdkAuthToken(token: nil).success).to(beFalse())
        }

        it("SdkAuthErrorCallback maps JWT errors to Android error codes") {
            let mock = MockExponea()
            BloomreachSdkIOS.instance.setupExponeaSDK(type: mock)
            var payloads: [[String: Any]] = []
            BloomreachSdkIOS.instance.setSdkAuthErrorCallback { result in
                if let data = result.data.data(using: .utf8),
                   let payload = try? JSONSerialization.jsonObject(with: data) as? [String: Any] {
                    payloads.append(payload)
                }
            }
            mock.jwtErrorHandler?(JwtErrorContext(reason: .expired, customerIds: ["registered": "john"]))
            mock.jwtErrorHandler?(JwtErrorContext(reason: .invalid))
            expect(payloads.count).to(equal(2))
            expect(payloads[0]["errorCode"] as? String).to(equal("TOKEN_EXPIRED"))
            expect(payloads[0]["customerIds"] as? [String: String]).to(equal(["registered": "john"]))
            expect(payloads[1]["errorCode"] as? String).to(equal("TOKEN_REJECTED"))
        }

        it("InApp click") {
            BloomreachSdkIOS.instance.setupExponeaSDK(type: MockExponea())
            var message: [String: Any] = [:]
            message["id"] = "id"
            message["isHtml"] = true
            message["variantId"] = 1
            let data: [String: Any] = [
                "message": message.jsonData as Any,
                "buttonText": "Button text",
                "buttonLink": "Button link"
            ]
            _ = BloomreachSdkIOS.instance.trackInAppMessageClick(data: data)
            let exponea = (BloomreachSdkIOS.instance.exponeaSDK as! MockExponea)
            let found = exponea.calls.first(where: { $0.name == "trackInAppMessageClick" })
            let msg = (found?.params[0] as! InAppMessage)
            expect(msg.id).to(equal("id"))
            expect(msg.isHtml).to(beTrue())
            expect(msg.variantId).to(equal(1))
            expect((found?.params[1] as! String)).to(equal("Button text"))
            expect((found?.params[2] as! String)).to(equal("Button link"))
        }

        it("InApp close") {
            BloomreachSdkIOS.instance.setupExponeaSDK(type: MockExponea())
            var message: [String: Any] = [:]
            message["id"] = "id"
            message["isHtml"] = true
            message["variantId"] = 1
            let data: [String: Any] = [
                "message": message.jsonData as Any,
                "isUserInteraction": false
            ]
            _ = BloomreachSdkIOS.instance.trackInAppMessageClose(data: data)
            let exponea = (BloomreachSdkIOS.instance.exponeaSDK as! MockExponea)
            let found = exponea.calls.first(where: { $0.name == "trackInAppMessageClose" })
            let msg = (found?.params[0] as! InAppMessage)
            expect(msg.id).to(equal("id"))
            expect(msg.isHtml).to(beTrue())
            expect(msg.variantId).to(equal(1))
            expect((found?.params[1] as! Bool)).to(beFalse())
        }

        it("InApp trackInAppMessageCloseWithoutTrackingConsent") {
            BloomreachSdkIOS.instance.setupExponeaSDK(type: MockExponea())
            var message: [String: Any] = [:]
            message["id"] = "id"
            message["isHtml"] = true
            message["variantId"] = 1
            let data: [String: Any] = [
                "message": message.jsonData as Any,
                "isUserInteraction": true
            ]
            _ = BloomreachSdkIOS.instance.trackInAppMessageCloseWithoutTrackingConsent(data: data)
            let exponea = (BloomreachSdkIOS.instance.exponeaSDK as! MockExponea)
            let found = exponea.calls.first(where: { $0.name == "trackInAppMessageCloseWithoutTrackingConsent" })
            let msg = (found?.params[0] as! InAppMessage)
            expect(msg.id).to(equal("id"))
            expect(msg.isHtml).to(beTrue())
            expect(msg.variantId).to(equal(1))
            expect((found?.params[1] as! Bool)).to(beTrue())
        }
    }
}
