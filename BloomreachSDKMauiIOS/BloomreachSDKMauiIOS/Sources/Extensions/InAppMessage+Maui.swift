//
//  InAppMessage+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppMessage {
    init(mauiDataMap: [String: Any]) {
        self.init(
            id: mauiDataMap["id"] as? String ?? "",
            name: mauiDataMap["name"] as? String ?? "",
            rawMessageType: mauiDataMap["rawMessageType"] as? String,
            rawFrequency: mauiDataMap["rawFrequency"] as? String ?? "",
            variantId: mauiDataMap["variantId"] as? Int ?? 0,
            variantName: mauiDataMap["variantName"] as? String ?? "",
            trigger: .init(eventType: mauiDataMap["eventType"] as? String ?? "", filter: []),
            dateFilter: .init(enabled: false, startDate: nil, endDate: nil),
            payloadHtml: mauiDataMap["payloadHtml"] as? String,
            isHtml: mauiDataMap["isHtml"] as? Bool,
            hasTrackingConsent: mauiDataMap["rawHasTrackingConsent"] as? Bool ?? mauiDataMap["hasTrackingConsent"] as? Bool,
            consentCategoryTracking: mauiDataMap["consentCategoryTracking"] as? String,
            isRichText: mauiDataMap["isRichText"] as? Bool ?? false
        )
    }
}
