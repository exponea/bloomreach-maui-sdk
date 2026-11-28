//
//  Date.swift
//  BloomreachSDKMauiIOS
//
//  Created by Adam Mihalik on 24/05/2024.
//

import Foundation

extension Date {
    static func tryParse(key: String, from source: [String: Any]) -> Date? {
        guard let valueRaw = source[key] else {
            return nil
        }
        if let valueDouble = valueRaw as? Double {
            return Date(timeIntervalSince1970: valueDouble)
        }
        if let valueInt = valueRaw as? Int {
            return Date(timeIntervalSince1970: Double(valueInt))
        }
        return nil
    }
}
