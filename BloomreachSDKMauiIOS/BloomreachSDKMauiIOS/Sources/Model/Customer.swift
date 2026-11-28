//
//  Customer.swift
//  BloomreachSDKMauiIOS
//
//  Created by Ankmara on 28.08.2023.
//

import Foundation
import ExponeaSDK

struct Customer {

    let customerIds: [String: String]?
    let properties: [String: JSONConvertible]
    let timestamp: Double?
    let sdkAuthToken: String?

    init(data: [String: Any]) {
        customerIds = data["customerIds"] as? [String: String]
        properties = JsonDataParser.parse(dictionary: data["properties"] as? [String: Any] ?? [:])
        timestamp = data["timestamp"] as? Double
        sdkAuthToken = data["sdkAuthToken"] as? String
    }
}
