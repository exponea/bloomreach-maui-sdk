//
//  InAppContentBlocksStatus+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppContentBlocksStatus {
    static func parse(mauiValue: String?) -> InAppContentBlocksStatus {
        switch mauiValue?.lowercased() {
        case "ok": return .ok
        case "filternotmatched": return .filterNotMatched
        case "doesnotexist": return .doesNotExist
        default: return .filterNotMatched
        }
    }
    var mauiValue: String {
        switch self {
        case .ok: return "Ok"
        case .filterNotMatched: return "FilterNotMatched"
        case .doesNotExist: return "DoesNotExist"
        @unknown default: return "Unknown"
        }
    }
}
