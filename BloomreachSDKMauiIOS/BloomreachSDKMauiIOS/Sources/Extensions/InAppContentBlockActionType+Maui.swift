//
//  InAppContentBlockActionType+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppContentBlockActionType {
    static func parse(mauiValue: String) -> InAppContentBlockActionType? {
        switch mauiValue.lowercased() {
        case "deeplink": return InAppContentBlockActionType.deeplink
        case "browser": return InAppContentBlockActionType.browser
        case "close": return InAppContentBlockActionType.close
        case "unknown": return InAppContentBlockActionType.unknown
        default:
            return nil
        }
    }
    var mauiValue: String {
        switch self {
        case .deeplink: return "Deeplink"
        case .browser: return "Browser"
        case .close: return "Close"
        case .unknown: return "Unknown"
        @unknown default: return "Unknown"
        }
    }
}
