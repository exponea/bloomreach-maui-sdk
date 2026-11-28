//
//  DateFilter+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

public extension InAppContentBlockResponse.DateFilter {
    static func parse(mauiDataMap: [String: Any]) -> InAppContentBlockResponse.DateFilter? {
        guard let enabled = mauiDataMap["enabled"] as? Bool else { return nil }
        var nativeFormat: [String: Any] = [:]
        nativeFormat["enabled"] = enabled
        if let fromDate = mauiDataMap["fromDate"] {
            nativeFormat["from_date"] = fromDate
        }
        if let toDate = mauiDataMap["toDate"] {
            nativeFormat["to_date"] = toDate
        }
        guard let nativeFormatJson = nativeFormat.jsonData else {
            return nil
        }
        return try? JSONDecoder().decode(InAppContentBlockResponse.DateFilter.self, from: Data(nativeFormatJson.utf8))
    }
    var mauiJson: [String: Any] {
        guard let nativeFormatData = try? JSONEncoder().encode(self),
              let nativeFormatJson = try? JSONSerialization.jsonObject(with: nativeFormatData),
              let nativeFormatMap = nativeFormatJson as? [String: Any]
        else {
            return [:]
        }
        var mauiFormatMap: [String: Any] = [:]
        mauiFormatMap["enabled"] = nativeFormatMap["enabled"]
        if let fromSeconds = nativeFormatMap["from_date"] {
            mauiFormatMap["fromDate"] = fromSeconds
        }
        if let toSeconds = nativeFormatMap["to_date"] {
            mauiFormatMap["toDate"] = toSeconds
        }
        return mauiFormatMap
    }
}
