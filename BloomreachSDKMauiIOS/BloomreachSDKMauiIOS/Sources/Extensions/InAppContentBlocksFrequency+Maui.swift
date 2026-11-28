//
//  InAppContentBlocksFrequency+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppContentBlocksFrequency {
    static func parse(mauiValue: String?) -> InAppContentBlocksFrequency {
        switch mauiValue?.lowercased() {
        case "always": return .always
        case "oncepervisit": return .oncePerVisit
        case "onlyonce": return .onlyOnce
        case "untilvisitorinteracts": return .untilVisitorInteracts
        default: return InAppContentBlocksFrequency.always
        }
    }
    var mauiValue: String {
        switch self {
        case .always: return "always"
        case .oncePerVisit: return "oncepervisit"
        case .onlyOnce: return "onlyonce"
        case .untilVisitorInteracts: return "untilvisitorinteracts"
        @unknown default: return "unknown"
        }
    }
}
