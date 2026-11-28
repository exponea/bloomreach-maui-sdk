//
//  LoggerBridge.swift
//  BloomreachSDKMauiIOS
//

import Foundation
import ExponeaSDK

/// Forwards native SDK log lines to .NET. A single native log hook is installed; the .NET side fans out
/// to any number of registered handlers. The iOS SDK only invokes hooks for lines that pass its log level.
final class LoggerBridge {
    static let shared = LoggerBridge()

    private let lock = NSLock()
    private var hookId: String?
    // Delivering a line must not produce further lines on the same thread.
    private let deliveringKey = "BloomreachMauiLoggerBridge.delivering"

    var isRegistered: Bool {
        lock.lock()
        defer { lock.unlock() }
        return hookId != nil
    }

    func register(onEntry: @escaping ([String: String]) -> Void) {
        unregister()
        let id = Exponea.logger.addLogHook { [deliveringKey] line in
            let thread = Thread.current
            if thread.threadDictionary[deliveringKey] as? Bool == true { return }
            thread.threadDictionary[deliveringKey] = true
            defer { thread.threadDictionary[deliveringKey] = false }
            onEntry(["level": LoggerBridge.level(of: line), "message": line])
        }
        lock.lock()
        hookId = id
        lock.unlock()
    }

    func unregister() {
        lock.lock()
        let id = hookId
        hookId = nil
        lock.unlock()
        if let id {
            Exponea.logger.removeLogHook(with: id)
        }
    }

    /// The iOS SDK passes only the formatted line ("<date> [EXP-iOS] ❗️ ERROR [File]:line func: message").
    static func level(of line: String) -> String {
        if line.contains(LogLevel.error.name) { return "error" }
        if line.contains(LogLevel.warning.name) { return "warning" }
        if line.contains(LogLevel.verbose.name) { return "verbose" }
        return "info"
    }
}
