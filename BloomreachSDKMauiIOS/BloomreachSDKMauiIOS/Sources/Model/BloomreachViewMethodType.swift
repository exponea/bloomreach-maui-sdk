//
//  BloomreachViewMethodType.swift
//  BloomreachSDKMauiIOS
//
//  Created by Michal Severín on 02.11.2023.
//

import Foundation

public enum BloomreachViewMethodType {
    
    case fetchStaticContentBlock(data: String?)
    case unsupported

    init(method: String?, params: String?) {
        guard let methodName = method else {
            self = .unsupported
            return
        }
        switch methodName.lowercased() {
        case "getstaticcontentblockview":
            self = .fetchStaticContentBlock(data: params)
        default:
            self = .unsupported
        }
    }
}
