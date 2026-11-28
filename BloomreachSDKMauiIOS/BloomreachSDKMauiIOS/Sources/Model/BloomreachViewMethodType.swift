//
//  BloomreachViewMethodType.swift
//  BloomreachSDKMauiIOS
//
//  Created by Ankmara on 02.11.2023.
//

import Foundation

public enum BloomreachViewMethodType {

    case fetchStaticContentBlock(data: [String: Any])
    case fetchContentBlockCarousel(data: [String: Any])
    case unsupported

    init(method: String?, params: String?) {
        guard let methodName = method else {
            self = .unsupported
            return
        }
        switch methodName.lowercased() {
        case "getinappcontentblockscarousel":
            self = .fetchContentBlockCarousel(data: params.json)
        case "getinappcontentblocksplaceholder":
            self = .fetchStaticContentBlock(data: params.json)
        default:
            self = .unsupported
        }
    }
}
