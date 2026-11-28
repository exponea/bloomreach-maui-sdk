//
//  InAppContentBlockAction+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppContentBlockAction {
    init?(mauiDataMap: [String: Any]) {
        guard let typeMaui = mauiDataMap["type"] as? String,
                  let type = InAppContentBlockActionType.parse(mauiValue: typeMaui) else {
            return nil
        }
        let name = mauiDataMap["name"] as? String
        let url = mauiDataMap["url"] as? String
        self.init(
            name: name,
            url: url,
            type: type
        )
    }
    var mauiJson: [String: Any] {
        var data: [String: Any] = [:]
        data["type"] = self.type.mauiValue
        if let name = self.name {
            data["name"] = name
        }
        if let url = self.url {
            data["url"] = url
        }
        return data
    }
}
