//
//  PersonalizedInAppContentBlockResponse+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension PersonalizedInAppContentBlockResponse {
    static func parse(mauiDataMap: [String: Any]?) -> PersonalizedInAppContentBlockResponse? {
        guard let mauiDataMap,
              let id = mauiDataMap["id"] as? String,
              let ttlSeconds = mauiDataMap["ttlSeconds"] as? Int else {
            return nil
        }
        var nativeFormat: [String: Any] = [:]
        nativeFormat["id"] = id
        nativeFormat["status"] = InAppContentBlocksStatus.parse(mauiValue: mauiDataMap["status"] as? String).rawValue
        nativeFormat["ttl_seconds"] = ttlSeconds
        nativeFormat["has_tracking_consent"] = mauiDataMap["hasTrackingConsent"] as? Bool ?? true
        if let variantId = mauiDataMap["variantId"] as? Int {
            nativeFormat["variant_id"] = variantId
        }
        if let variantName = mauiDataMap["variantName"] as? String {
            nativeFormat["variant_name"] = variantName
        }
        if let contentType = InAppContentBlockContentType.parse(mauiValue: mauiDataMap["contentType"] as? String) {
            nativeFormat["content_type"] = contentType.rawValue
        }
        if let content = Content.parse(mauiDataMap: mauiDataMap["content"] as? [String: Any]) {
            nativeFormat["content"] = [
                "html": content.html
            ]
        }
        guard let nativeFormatJson = nativeFormat.jsonData else {
            return nil
        }
        return try? JSONDecoder().decode(PersonalizedInAppContentBlockResponse.self, from: Data(nativeFormatJson.utf8))
    }
}
