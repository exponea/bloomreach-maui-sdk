//
//  InAppContentBlockContentType+Maui.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation
import ExponeaSDK

extension InAppContentBlockContentType {
    static func parse(mauiValue: String?) -> InAppContentBlockContentType? {
        switch mauiValue?.lowercased() {
        case "html": return .html
        case "native": return .native
        default: return nil
        }
    }
    var mauiValue: String {
        switch self {
        case .html: return "Html"
        case .native: return "Native"
        @unknown default: return "Unknown"
        }
    }
}
