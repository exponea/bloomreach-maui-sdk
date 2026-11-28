//
//  InAppContentBlock.Content+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension Content {
    static func parse(mauiDataMap: [String: Any]?) -> Content? {
        guard let mauiDataMap,
              mauiDataMap["html"] is String,
              let nativeFormatJson = mauiDataMap.jsonData else {
            return nil
        }
        return try? JSONDecoder().decode(Content.self, from: Data(nativeFormatJson.utf8))
    }
    var mauiJson: [String: Any] {
        return [
            "html": self.html
        ]
    }
}
