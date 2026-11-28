//
//  Configuration.swift
//  BloomreachSDKMauiIOS
//
//  Created by Ankmara on 28.08.2023.
//

import Foundation
import ExponeaSDK

struct Configuration {

    // Absent values stay nil so the native SDK applies its own defaults
    let appGroup: String?
    let advancedAuthEnabled: Bool?
    let allowDefaultCustomerProperties: Bool?
    let automaticSessionTracking: Bool?
    let baseUrl: String?
    let flushEventMaxRetries: Int?
    let projectToken: String?
    let requirePushAuthorization: Bool?
    let sessionTimeout: Double?
    let token: String?
    var tokenTrackFrequency: TokenTrackFrequency?
    let inAppContentBlocksPlaceholders: [String]?
    let manualSessionAutoClose: Bool?
    let applicationID: String?
    let regenerateDeviceIdOnAnonymize: Bool?
    let streamId: String?
    let projectRouteMap: [String: Any]?
    let defaultProperties: [String: Any]?

    init(data: [String: Any]) throws {
        appGroup = (data["appGroup"] as? String).flatMap { $0.isEmpty ? nil : $0 }
        advancedAuthEnabled = data["advancedAuthEnabled"] as? Bool
        allowDefaultCustomerProperties = data["allowDefaultCustomerProperties"] as? Bool
        automaticSessionTracking = data["automaticSessionTracking"] as? Bool
        baseUrl = (data["baseUrl"] as? String).flatMap { $0.isEmpty ? nil : $0 }
        flushEventMaxRetries = data["maxTries"] as? Int
        projectToken = data["projectToken"] as? String
        requirePushAuthorization = data["requirePushAuthorization"] as? Bool
        sessionTimeout = data["sessionTimeout"] as? Double
        token = data["authorization"] as? String
        if let tokenTrackFrequency = data["tokenTrackFrequency"] as? String {
            switch tokenTrackFrequency {
            case "token_change":
                self.tokenTrackFrequency = .onTokenChange
            case "daily":
                self.tokenTrackFrequency = .daily
            case "every_launch":
                self.tokenTrackFrequency = .everyLaunch
            default:
                throw BloomreachError.invalidValue(key: "tokenTrackFrequency", value: tokenTrackFrequency)
            }
        }
        inAppContentBlocksPlaceholders = data["inAppContentBlockPlaceholdersAutoLoad"] as? [String]
        manualSessionAutoClose = data["manualSessionAutoClose"] as? Bool
        applicationID = (data["applicationId"] as? String).flatMap { $0.isEmpty ? nil : $0 }
        regenerateDeviceIdOnAnonymize = data["regenerateDeviceIdOnAnonymize"] as? Bool
        streamId = (data["streamId"] as? String).flatMap { $0.isEmpty ? nil : $0 }
        projectRouteMap = data["projectRouteMap"] as? [String: Any]
        defaultProperties = data["defaultProperties"] as? [String: Any]
    }
}

enum BloomreachError: LocalizedError {
    case invalidValue(key: String, value: String)
    case missingProperty(key: String)

    var errorDescription: String? {
        switch self {
        case let .invalidValue(key, value): return "Invalid value '\(value)' for '\(key)'."
        case let .missingProperty(key): return "Property '\(key)' is required."
        }
    }
}
