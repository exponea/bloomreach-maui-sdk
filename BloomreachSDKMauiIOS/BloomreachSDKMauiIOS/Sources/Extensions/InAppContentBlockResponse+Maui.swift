//
//  InAppContentBlockResponse+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppContentBlockResponse {
    init?(mauiDataMap: [String: Any]) {
        guard let id = mauiDataMap["id"] as? String,
              let name = mauiDataMap["name"] as? String,
              let dateFilterMap = mauiDataMap["dateFilter"] as? [String: Any],
              let dateFilter = DateFilter.parse(mauiDataMap: dateFilterMap),
              let placeholders = mauiDataMap["placeholders"] as? [String],
              let isPersonalized = mauiDataMap["isContentPersonalized"] as? Bool
        else {
            return nil
        }
        self.init(
            id: id,
            name: name,
            dateFilter: dateFilter,
            frequency: InAppContentBlocksFrequency.parse(mauiValue: mauiDataMap["frequency"] as? String),
            placeholders: placeholders,
            tags: [],
            loadPriority: mauiDataMap["priority"] as? Int ?? 0,
            content: nil,
            personalized: nil
        )
        self.trackingConsentCategory = mauiDataMap["consentCategoryTracking"] as? String
        if isPersonalized {
            self.content = nil
            self.contentType = nil
            self.personalizedMessage = PersonalizedInAppContentBlockResponse.parse(mauiDataMap: mauiDataMap)
        } else {
            self.content = Content.parse(mauiDataMap: mauiDataMap["content"] as? [String: Any])
            self.contentType = InAppContentBlockContentType.parse(mauiValue: mauiDataMap["contentType"] as? String)
        }
    }
    var mauiJson: [String: Any] {
        var data: [String: Any] = [:]
        data["id"] = self.id
        data["name"] = self.name
        data["dateFilter"] = self.dateFilter.mauiJson
        if let frequency = self.frequency {
            data["frequency"] = frequency.mauiValue
        }
        if let priority = self.loadPriority {
            data["priority"] = priority
        }
        if let consentCategoryTracking = self.trackingConsentCategory {
            data["consentCategoryTracking"] = consentCategoryTracking
        }
        if let content = self.personalizedMessage?.content ?? self.content {
            data["content"] = content.mauiJson
        }
        data["placeholders"] = self.placeholders
        data["status"] = (self.personalizedMessage?.status ?? InAppContentBlocksStatus.ok)?.mauiValue
        if let ttlSeconds = self.personalizedMessage?.ttlSeconds {
            data["ttlSeconds"] = ttlSeconds
        }
        data["hasTrackingConsent"] = self.personalizedMessage?.hasTrackingConsent ?? true
        if let variantId = self.personalizedMessage?.variantId {
            data["variantId"] = variantId
        }
        if let variantName = self.personalizedMessage?.variantName {
            data["variantName"] = variantName
        }
        if let contentType = self.personalizedMessage?.contentType ?? self.contentType {
            data["contentType"] = contentType.mauiValue
        }
        data["isContentPersonalized"] = self.contentType == nil
        return data
    }
}
