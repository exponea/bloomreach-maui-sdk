using System.Runtime.Versioning;
using Bloomreach.Utils;
using Bloomreach.View;
#if IOS
using UIKit;
using UserNotifications;
using Foundation;
#endif

namespace Bloomreach
{
    public class BloomreachSDK
    {

        private static bool _safeMode = true;

        public static BloomreachSDK Instance = new BloomreachSDK();

        protected internal MethodChannelConsumer Channel;

        internal ButtonStyle AppInboxButtonStyle = BuildDefaultAppInboxButtonStyle();

        protected internal BloomreachSDK()
        {
            Channel = new MethodChannelConsumer();
        }

        public static void Anonymize(Project? project = null, IDictionary<EventType, IList<Project>>? projectMapping = null)
        {
            Instance.Channel.InvokeMethod("Anonymize", ConverterUtils.SerializeInput(new Dictionary<string, object?>()
            {
                { "project", project },
                { "projectMapping", projectMapping }
            }));
        }

        /// <summary>
        /// Anonymizes the current customer and switches tracking to an event stream.
        /// Project route maps don't apply to streams. Without <paramref name="baseUrl"/>, the SDK default base URL
        /// https://api.exponea.com is used, as in the native SDKs.
        /// </summary>
        public static void AnonymizeToStream(string streamId, string? baseUrl = null)
        {
            Instance.Channel.InvokeMethod("Anonymize", ConverterUtils.SerializeInput(new Dictionary<string, object?>()
            {
                { "stream", new Dictionary<string, object?>() { { "streamId", streamId }, { "baseUrl", baseUrl } } }
            }));
        }

        public static void SetCheckPushSetup(bool enable)
        {
            Instance.Channel.InvokeMethod("SetCheckPushSetup", ConverterUtils.SerializeInput(enable));
        }

        public static bool GetCheckPushSetup()
        {
            string? result = Instance.Channel.InvokeMethod("GetCheckPushSetup", null);
            return ConverterUtils.ToBool(result);
        }

        /// <summary>
        /// Configures the SDK. Optionally identifies the customer right away; for event streams,
        /// <see cref="Customer.SdkAuthToken"/> provides the initial SDK auth token.
        /// </summary>
        public static void Configure(Configuration config, Customer? identity = null)
        {
            var serialized = ConverterUtils.SerializeInput(config);
            if (identity != null && serialized != null)
            {
                var data = Newtonsoft.Json.Linq.JObject.Parse(serialized);
                data["customerIdentity"] = Newtonsoft.Json.Linq.JObject.Parse(ConverterUtils.SerializeInput(new Dictionary<string, object?>()
                {
                    { "customerIds", identity.CustomerIds },
                    { "sdkAuthToken", identity.SdkAuthToken }
                })!);
                serialized = data.ToString(Newtonsoft.Json.Formatting.None);
            }
            Instance.Channel.InvokeMethod("Configure", serialized);
        }

        public static string? GetCustomerCookie()
        {
            return Instance.Channel.InvokeMethod("GetCustomerCookie", null);
        }

        public static IDictionary<string, object> GetDefaultProperties()
        {
            string? result = Instance.Channel.InvokeMethod("GetDefaultProperties", null);
            Dictionary<string, object> emptyDic = new();
            if (result == null)
            {
                return emptyDic;
            }
            try
            {
                return ConverterUtils.DeserializeOutput<IDictionary<string, object>>(result) ?? emptyDic;
            }
            catch
            {
                // TODO: log or throw
                return emptyDic;
            }
        }

        public static void SetDefaultProperties(IDictionary<string, object> defaultProperties)
        {
            Instance.Channel.InvokeMethod("SetDefaultProperties", ConverterUtils.SerializeInput(defaultProperties));
        }

        public static Task<bool> FlushData()
        {
            var flush = new TaskCompletionSource<bool>();
            try
            {
                Instance.Channel.InvokeMethodAsync("FlushData", null, (result, exception) =>
                {
                    ApplyBoolResultToTask(flush, result, exception);
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
                flush.SetResult(false);
            }
            return flush.Task;
        }

        /// <summary>
        /// Stops the SDK integration: tracking, push handling, in-app messages and all other features are turned off
        /// and locally stored data is deleted. The SDK can be configured again afterwards.
        /// </summary>
        /// <returns>True when the integration was stopped; false if the SDK was not configured.</returns>
        public static Task<bool> StopIntegration()
        {
            var stop = new TaskCompletionSource<bool>();
            try
            {
                Instance.Channel.InvokeMethodAsync("StopIntegration", null, (result, exception) =>
                {
                    ApplyBoolResultToTask(stop, result, exception);
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
                stop.SetResult(false);
            }
            return stop.Task;
        }

        /// <summary>
        /// Deletes all customer data the SDK stored locally, without configuring the SDK.
        /// Only available while the SDK is not running: before <see cref="Configure"/> or after <see cref="StopIntegration"/>.
        /// </summary>
        /// <param name="appGroup">iOS app group used by your app and notification extensions. Required on iOS, ignored on Android.</param>
        public static void ClearLocalCustomerData(string? appGroup = null)
        {
            Instance.Channel.InvokeMethod("ClearLocalCustomerData", appGroup);
        }

        /// <summary>
        /// Fetches the customer's segments for an exposing category.
        /// </summary>
        /// <param name="exposingCategory">Segmentation category, for example <c>discovery</c>, <c>merchandising</c> or <c>content</c>.</param>
        /// <param name="force">If true, always fetches from the platform instead of using the SDK's cache.</param>
        /// <returns>The segments; an empty list if the SDK is not configured or the fetch fails.</returns>
        public static Task<List<Segment>> GetSegments(string exposingCategory, bool force = false)
        {
            var request = new Dictionary<string, object>
            {
                { "exposingCategory", exposingCategory },
                { "force", force },
            };
            return InvokeFetchMethod("GetSegments", ConverterUtils.SerializeInput(request), new List<Segment>());
        }

        /// <summary>
        /// Registers a callback that is notified whenever the segments of its category change.
        /// Each callback instance is registered separately; registering the same instance again replaces it.
        /// </summary>
        public static void RegisterSegmentationDataCallback(SegmentationDataCallback callback)
        {
            var request = new Dictionary<string, object>
            {
                { "callbackId", callback.CallbackId },
                { "exposingCategory", callback.ExposingCategory },
                { "includeFirstLoad", callback.IncludeFirstLoad },
            };
            try
            {
                Instance.Channel.InvokeMethodAsync("RegisterSegmentationDataCallback", ConverterUtils.SerializeInput(request), (result, exception) =>
                {
                    if (exception != null)
                    {
                        Log(exception);
                        return;
                    }
                    var segments = ConverterUtils.DeserializeOutput<List<Segment>>(result);
                    if (segments != null)
                    {
                        callback.OnNewData(segments);
                    }
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
            }
        }

        /// <summary>
        /// Stops notifying a callback registered with <see cref="RegisterSegmentationDataCallback"/>.
        /// </summary>
        public static void UnregisterSegmentationDataCallback(SegmentationDataCallback callback)
        {
            Instance.Channel.InvokeMethod("UnregisterSegmentationDataCallback", callback.CallbackId);
        }

        private static readonly object LoggerCallbacksLock = new();
        private static readonly List<Action<LogEntry>> LoggerCallbacks = new();

        /// <summary>
        /// Receives every log entry the native SDK writes at or above the level set with <see cref="SetLogLevel"/>.
        /// Several callbacks can be registered. Callbacks may run on a background thread and must not block.
        /// </summary>
        public static void RegisterLoggerCallback(Action<LogEntry> callback)
        {
            bool first;
            lock (LoggerCallbacksLock)
            {
                if (LoggerCallbacks.Contains(callback)) return;
                LoggerCallbacks.Add(callback);
                first = LoggerCallbacks.Count == 1;
            }
            if (!first) return;
            try
            {
                Instance.Channel.InvokeMethodAsync("RegisterLoggerCallback", null, (result, exception) =>
                {
                    if (exception != null) return;
                    var entry = ConverterUtils.DeserializeOutput<LogEntry>(result);
                    if (entry == null) return;
                    Action<LogEntry>[] callbacks;
                    lock (LoggerCallbacksLock)
                    {
                        callbacks = LoggerCallbacks.ToArray();
                    }
                    foreach (var registered in callbacks)
                    {
                        try
                        {
                            registered(entry);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine($"Bloomreach logger callback failed: {e}");
                        }
                    }
                });
            }
            catch (Exception e)
            {
                lock (LoggerCallbacksLock)
                {
                    LoggerCallbacks.Remove(callback);
                }
                ThrowOrLog(e);
            }
        }

        /// <summary>Removes a callback registered with <see cref="RegisterLoggerCallback"/>.</summary>
        public static void UnregisterLoggerCallback(Action<LogEntry> callback)
        {
            bool last;
            lock (LoggerCallbacksLock)
            {
                if (!LoggerCallbacks.Remove(callback)) return;
                last = LoggerCallbacks.Count == 0;
            }
            if (last)
            {
                Instance.Channel.InvokeMethod("UnregisterLoggerCallback", null);
            }
        }

        /// <summary>
        /// Sets the SDK auth token (JWT) for an event stream integration, for example when the previous one expired.
        /// Has no effect for project integrations.
        /// </summary>
        public static void SetSdkAuthToken(string token)
        {
            Instance.Channel.InvokeMethod("SetSdkAuthToken", token);
        }

        /// <summary>
        /// Called when the SDK needs a new SDK auth token: it is missing, expired, about to expire or was rejected.
        /// Respond by calling <see cref="SetSdkAuthToken"/>. Only one callback is active; setting a new one replaces it.
        /// </summary>
        public static void SetSdkAuthErrorCallback(Action<SdkAuthError> callback)
        {
            try
            {
                Instance.Channel.InvokeMethodAsync("SetSdkAuthErrorCallback", null, (result, exception) =>
                {
                    if (exception != null)
                    {
                        Log(exception);
                        return;
                    }
                    var error = ConverterUtils.DeserializeOutput<SdkAuthError>(result);
                    if (error != null)
                    {
                        callback(error);
                    }
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
            }
        }

        /// <summary>Removes the callback set with <see cref="SetSdkAuthErrorCallback"/>.</summary>
        public static void RemoveSdkAuthErrorCallback()
        {
            Instance.Channel.InvokeMethod("RemoveSdkAuthErrorCallback", null);
        }

        /// <summary>Runtime control of in-app content blocks (prefetch, availability, invalidation).</summary>
        public static InAppContentBlocksController InAppContentBlocks { get; } = new();

        public static FlushMode GetFlushMode()
        {
            string? result = Instance.Channel.InvokeMethod("GetFlushMode", null);
            if (result == null)
            {
                return FlushMode.Unknown;
            }
            switch (result.ToLowerInvariant())
            {
                case "app_close":
                case "automatic":
                    return FlushMode.AppClose;
                case "immediate":
                    return FlushMode.Immediate;
                case "manual":
                    return FlushMode.Manual;
                case "period":
                case "periodic":
                    return FlushMode.Period;
                default:
                    // TODO: log or throw
                    return FlushMode.Unknown;
            }
        }

        public static void SetFlushMode(FlushMode mode)
        {
            string flushModeString;
            switch (mode)
            {
                case FlushMode.Unknown:
                    // TODO: log or throw
                    return;
                case FlushMode.AppClose:
                    flushModeString = "app_close";
                    break;
                case FlushMode.Immediate:
                    flushModeString = "immediate";
                    break;
                case FlushMode.Manual:
                    flushModeString = "manual";
                    break;
                case FlushMode.Period:
                    flushModeString = "period";
                    break;
                default:
                    // TODO: log or throw
                    return;
            }
            Instance.Channel.InvokeMethod("SetFlushMode", flushModeString);
        }

        public static TimeSpan GetFlushPeriod()
        {
            string? result = Instance.Channel.InvokeMethod("GetFlushPeriod", null);
            long periodMillis = 0;
            if (result != null)
            {
                try
                {
                    periodMillis = Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture);
                }
                catch
                {
                    // TODO: log or throw
                }
            }
            return TimeSpan.FromMilliseconds(periodMillis);
        }

        public static void SetFlushPeriod(TimeSpan period)
        {
            Instance.Channel.InvokeMethod("SetFlushPeriod", ConverterUtils.SerializeInput(period.Ticks / TimeSpan.TicksPerMillisecond));
        }

        public static void IdentifyCustomer(Customer customer)
        {
            Instance.Channel.InvokeMethod("IdentifyCustomer", ConverterUtils.SerializeInput(customer));
        }

        public static bool IsAutomaticSessionTracking()
        {
            string? result = Instance.Channel.InvokeMethod("IsAutomaticSessionTracking", null);
            return ConverterUtils.ToBool(result);
        }

        public static void SetAutomaticSessionTracking(bool enabled)
        {
            Instance.Channel.InvokeMethod("SetAutomaticSessionTracking", ConverterUtils.SerializeInput(enabled));
        }

        public static bool IsAutoPushNotification()
        {
            string? result = Instance.Channel.InvokeMethod("IsAutoPushNotification", null);
            return ConverterUtils.ToBool(result);
        }

        public static bool IsConfigured()
        {
            string? result = Instance.Channel.InvokeMethod("IsConfigured", null);
            return ConverterUtils.ToBool(result);
        }

        public static LogLevel GetLogLevel()
        {
            string? result = Instance.Channel.InvokeMethod("GetLogLevel", null);
            if (result == null)
            {
                return LogLevel.Unknown;
            }
            switch (result.ToLowerInvariant())
            {
                case "none":
                case "off":
                    return LogLevel.Off;
                case "error":
                    return LogLevel.Error;
                case "warning":
                case "warn":
                    return LogLevel.Warn;
                case "info":
                    return LogLevel.Info;
                case "debug":
                    return LogLevel.Debug;
                case "verbose":
                    return LogLevel.Verbose;
                default:
                    // TODO: log or throw
                    return LogLevel.Unknown;
            }
        }

        public static void SetLogLevel(LogLevel level)
        {
            var serializedLogLevel = ConverterUtils.SerializeInput(level);
            var normalizedLogLevel = ConverterUtils.TrimQuotes(serializedLogLevel);
            Instance.Channel.InvokeMethod("SetLogLevel", normalizedLogLevel);
        }

        public static TimeSpan GetSessionTimeout()
        {
            string? result = Instance.Channel.InvokeMethod("GetSessionTimeout", null);
            long timeoutMillis = 0;
            if (result != null)
            {
                try
                {
                    timeoutMillis = Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture);
                }
                catch
                {
                    // TODO: log or throw
                }
            }
            return TimeSpan.FromMilliseconds(timeoutMillis);
        }

        public static void SetSessionTimeout(TimeSpan timeout)
        {
            Instance.Channel.InvokeMethod("SetSessionTimeout", ConverterUtils.SerializeInput(timeout.Ticks / TimeSpan.TicksPerMillisecond));
        }

        public static TokenTrackFrequency GetTokenTrackFrequency()
        {
            string? result = Instance.Channel.InvokeMethod("GetTokenTrackFrequency", null);
            if (result == null)
            {
                // TODO: log or throw
                return TokenTrackFrequency.OnTokenChange;
            }
            switch (result.ToLowerInvariant())
            {
                case "on_token_change":
                case "ontokenchange":
                    return TokenTrackFrequency.OnTokenChange;
                case "every_launch":
                case "everylaunch":
                    return TokenTrackFrequency.EveryLaunch;
                case "daily":
                    return TokenTrackFrequency.Daily;
                default:
                    // TODO: log or throw
                    return TokenTrackFrequency.OnTokenChange;
            }
        }

        public static void SetSafeMode(bool enabled)
        {
            _safeMode = enabled;
        }

        public static bool IsSafeMode()
        {
            return _safeMode;
        }

        public static void TrackPaymentEvent(Payment payment, double? timestamp = null)
        {
            Instance.Channel.InvokeMethod(
                "TrackPaymentEvent",
                ConverterUtils.SerializeInput(new Dictionary<string, object?>
                {
                    {"payment", payment},
                    {"timestamp", timestamp ?? ConverterUtils.GetNowInSeconds()}
                })
            );
        }

        public static void TrackEvent(Event evt, double? timestamp = null)
        {
            Instance.Channel.InvokeMethod(
                "TrackEvent",
                ConverterUtils.SerializeInput(new Dictionary<string, object?>
                {
                    {"event", evt},
                    {"timestamp", timestamp ?? ConverterUtils.GetNowInSeconds()}
                })
            );
        }

        public static void TrackSessionEnd()
        {
            Instance.Channel.InvokeMethod("TrackSessionEnd", null);
        }

        public static void TrackSessionStart()
        {
            Instance.Channel.InvokeMethod("TrackSessionStart", null);
        }

        [SupportedOSPlatform("android")]
        public static bool HandleRemoteMessage(NotificationPayload payload)
        {
            var serializedPayload = ConverterUtils.SerializeInput(payload.RawData);
            if (serializedPayload == null)
            {
                return false;
            }
            string? result = Instance.Channel.HandleRemoteMessage(serializedPayload);
            return ConverterUtils.ToBool(result);
        }

#if IOS
        [SupportedOSPlatform("ios")]
        public static bool HandleRemoteMessage(
            string appGroup,
            UNNotificationRequest request,
            Action<UNNotificationContent> contentHandler
        )
        {
            string? result = Instance.Channel.HandleRemoteMessage(appGroup, request, contentHandler);
            return ConverterUtils.ToBool(result);
        }

        [SupportedOSPlatform("ios")]
        public static void HandleRemoteMessageTimeWillExpire()
        {
            Instance.Channel.InvokeMethod("HandleRemoteMessageTimeWillExpire", null);
        }
        
        [SupportedOSPlatform("ios")]
        public static void HandleNotificationReceived(
            UNNotification notification,
            NSExtensionContext? extensionContext,
            UIViewController notificationViewController
        )
        {
            Instance.Channel.HandleNotificationReceived(notification, extensionContext, notificationViewController);
        }
#endif

        public static void HandlePushNotificationOpened(NotificationAction action)
        {
            Instance.Channel.InvokeMethod("HandlePushNotificationOpened", ConverterUtils.SerializeInput(action));
        }

        public static void HandlePushNotificationOpenedWithoutTrackingConsent(NotificationAction action)
        {
            Instance.Channel.InvokeMethod("HandlePushNotificationOpenedWithoutTrackingConsent", ConverterUtils.SerializeInput(action));
        }

        public static void HandleCampaignClick(Uri url)
        {
            Instance.Channel.InvokeMethod("HandleCampaignClick", url.ToString());
        }

        public static void HandleHmsPushToken(string pushToken)
        {
            Instance.Channel.InvokeMethod("HandleHmsPushToken", pushToken);
        }

        public static void HandlePushToken(string pushToken)
        {
            Instance.Channel.InvokeMethod("HandlePushToken", pushToken);
        }

#if IOS
        public static void HandlePushToken(NSData deviceToken)
        {
            var bytes = deviceToken.ToArray<byte>();
            var hexArray = bytes.Select(b => b.ToString("X2", System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var deviceTokenString = string.Join(string.Empty, hexArray);
            Instance.Channel.InvokeMethod("HandlePushToken", deviceTokenString);
        }
#endif

        public static bool IsBloomreachNotification(NotificationPayload notificationPayload)
        {
            var result = Instance.Channel.InvokeMethod(
                "IsBloomreachNotification",
                ConverterUtils.SerializeInput(notificationPayload.RawData)
            );
            return ConverterUtils.ToBool(result);
        }

        public static void TrackClickedPush(NotificationAction action)
        {
            Instance.Channel.InvokeMethod("TrackClickedPush", ConverterUtils.SerializeInput(action));
        }

        public static void TrackClickedPushWithoutTrackingConsent(NotificationAction action)
        {
            Instance.Channel.InvokeMethod(
                "TrackClickedPushWithoutTrackingConsent",
                ConverterUtils.SerializeInput(action)
            );
        }

        public static void TrackPushToken(string pushToken)
        {
            Instance.Channel.InvokeMethod("TrackPushToken", pushToken);
        }

        public static void TrackDeliveredPush(NotificationPayload payload)
        {
            Instance.Channel.InvokeMethod(
                "TrackDeliveredPush",
                ConverterUtils.SerializeInput(payload.RawData)
            );
        }

        public static void TrackDeliveredPushWithoutTrackingConsent(NotificationPayload payload)
        {
            Instance.Channel.InvokeMethod(
                "TrackDeliveredPushWithoutTrackingConsent",
                ConverterUtils.SerializeInput(payload.RawData)
            );
        }

        public static void TrackHmsPushToken(string pushToken)
        {
            Instance.Channel.InvokeMethod(
                "TrackHmsPushToken",
                pushToken
            );
        }

        public static Task<bool> RequestPushAuthorization()
        {
            var permissionRequest = new TaskCompletionSource<bool>();
            try
            {
                Instance.Channel.InvokeMethodAsync("RequestPushAuthorization", null, (result, exception) =>
                {
                    ApplyBoolResultToTask(permissionRequest, result, exception);
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
                permissionRequest.SetResult(false);
            }
            return permissionRequest.Task;
        }

        public static void SetReceivedPushCallback(Action<NotificationPayload> listener)
        {
            Instance.Channel.InvokeMethodAsync("SetReceivedPushCallback", null, (result, exception) =>
            {
                if (exception != null)
                {
                    ThrowOrLog(exception);
                    return;
                }
                if (result == null)
                {
                    Log("ReceivedPushCallback got empty notification data");
                    return;
                }
                try
                {
                    var rawPayload = ConverterUtils.DeserializeOutput<Dictionary<string, object>>(result);
                    if (rawPayload == null)
                    {
                        ThrowOrLog(BloomreachException.Common("ReceivedPushCallback got invalid notification data"));
                        return;
                    }
                    var payload = new NotificationPayload(rawPayload);
                    listener.Invoke(payload);
                }
                catch (Exception e)
                {
                    ThrowOrLog(e);
                }

            });
        }

        public static void SetOpenedPushCallback(Action<NotificationAction> listener)
        {
            Instance.Channel.InvokeMethodAsync("SetOpenedPushCallback", null, (result, exception) =>
            {
                if (exception != null)
                {
                    ThrowOrLog(exception);
                    return;
                }
                if (result == null)
                {
                    Log("SetOpenedPushCallback got empty notification action");
                    return;
                }
                try
                {
                    var payload = ConverterUtils.DeserializeOutput<NotificationAction>(result);
                    if (payload == null)
                    {
                        ThrowOrLog(BloomreachException.Common("SetOpenedPushCallback got invalid notification action"));
                        return;
                    }
                    listener.Invoke(payload);
                }
                catch (Exception e)
                {
                    ThrowOrLog(e);
                }
            });
        }

        /// <summary>Stops delivering opened push notifications to the callback set by <see cref="SetOpenedPushCallback"/>.</summary>
        public static void RemoveOpenedPushCallback()
        {
            Instance.Channel.InvokeMethod("RemoveOpenedPushCallback", null);
        }

        /// <summary>Stops delivering received push notifications to the callback set by <see cref="SetReceivedPushCallback"/>.</summary>
        public static void RemoveReceivedPushCallback()
        {
            Instance.Channel.InvokeMethod("RemoveReceivedPushCallback", null);
        }

        /// <summary>Enables or disables automatic push notification handling at runtime. Android only; iOS ignores it.</summary>
        public static void SetAutoPushNotification(bool enabled)
        {
            Instance.Channel.InvokeMethod("SetAutoPushNotification", ConverterUtils.SerializeInput(enabled));
        }

        /// <summary>Sets how long campaign click data stays valid. Android only; iOS ignores it.</summary>
        public static void SetCampaignTTL(TimeSpan ttl)
        {
            Instance.Channel.InvokeMethod("SetCampaignTTL", ConverterUtils.SerializeInput(ttl.TotalSeconds));
        }

        public static AppInboxButton? GetAppInboxButton()
        {
            return GetAppInboxNativeButton() == null ? null : new AppInboxButton();
        }

        internal static object? GetAppInboxNativeButton()
        {
            return Instance.Channel.InvokeUiMethod("GetAppInboxButton", null);
        }

        internal static object? GetInAppContentBlocksCarousel(
            string placeholderId,
            int maxMessagesCount,
            int scrollDelay,
            bool overrideDefaultBehavior,
            bool trackActions,
            Action<ContentBlockCarouselNativeData> onEvent,
            bool customFilter = false,
            bool customSort = false)
        {
            var configurationData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "maxMessagesCount", maxMessagesCount },
                { "scrollDelay", scrollDelay },
                { "overrideDefaultBehavior", overrideDefaultBehavior },
                { "trackActions", trackActions },
                { "customFilter", customFilter },
                { "customSort", customSort },
            };
            return Instance.Channel.InvokeAsyncMethodForUIWithMethod(
                "GetInAppContentBlocksCarousel",
                ConverterUtils.SerializeInput(configurationData),
                (nativeResult, exception) =>
                {
                    if (exception != null)
                    {
                        ThrowOrLog(exception);
                        return;
                    }
                    var data = ConverterUtils.DeserializeOutput<ContentBlockCarouselNativeData>(nativeResult?.Data);
                    if (data == null)
                    {
                        Log("Native InAppCB carousel sent an empty event");
                        return;
                    }
                    onEvent(data);
                }
            );
        }

        /// <summary>Answers a carousel filter/sort request with the chosen content block IDs, in order.</summary>
        internal static void RespondToContentBlockCarouselSelector(string requestId, IEnumerable<string> contentBlockIds)
        {
            Instance.Channel.InvokeMethod("ContentBlockCarouselSelectorResponse", ConverterUtils.SerializeInput(new Dictionary<string, object?>()
            {
                { "requestId", requestId },
                { "ids", contentBlockIds.ToList() }
            }));
        }

        internal static object? GetInAppContentBlocksPlaceholder(string placeholderId, bool invokeDefault, Action<InAppContentBlockNativeData> action)
        {
            var configurationData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "invokeDefault", invokeDefault }
            };
            return Instance.Channel.InvokeAsyncMethodForUIWithMethod(
                "GetInAppContentBlocksPlaceholder",
                ConverterUtils.SerializeInput(configurationData),
                (nativeActionResult, exception) =>
                {
                    if (exception != null)
                    {
                        ThrowOrLog(exception);
                        return;
                    }
                    if (nativeActionResult == null)
                    {
                        Log("Native InAppCB action got empty in app message data");
                        return;
                    }
                    var nativeActionData = ConverterUtils.DeserializeOutput<InAppContentBlockNativeData>(nativeActionResult?.Data);
                    action(nativeActionData);
                }
            );
        }

        public static void SetAppInboxProvider(AppInboxStyle style)
        {
            Instance.MergeAppInboxStyle(style.AppInboxButton);
            Instance.Channel.InvokeMethod("SetAppInboxProvider", ConverterUtils.SerializeInput(style));
        }

        public static Task<List<AppInboxMessage>> FetchAppInbox()
        {
            return InvokeFetchMethod<List<AppInboxMessage>>("FetchAppInbox", null, new List<AppInboxMessage>());
        }

        public static Task<AppInboxMessage?> FetchAppInboxItem(string messageId)
        {
            return InvokeFetchMethod<AppInboxMessage?>("FetchAppInboxItem", messageId, null);
        }

        public static Task<bool> MarkAppInboxAsRead(string messageId)
        {
            var request = new TaskCompletionSource<bool>();
            try
            {
                Instance.Channel.InvokeMethodAsync("MarkAppInboxAsRead", messageId, (result, exception) =>
                {
                    ApplyBoolResultToTask(request, result, exception);
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
                request.SetResult(false);
            }
            return request.Task;
        }

        public static void TrackAppInboxClick(AppInboxAction action, AppInboxMessage message)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "action", action },
                { "message", message },
            };
            Instance.Channel.InvokeMethod("TrackAppInboxClick", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackAppInboxClickWithoutTrackingConsent(AppInboxAction action, AppInboxMessage message)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "action", action },
                { "message", message },
            };
            Instance.Channel.InvokeMethod("TrackAppInboxClickWithoutTrackingConsent", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackAppInboxOpened(AppInboxMessage message)
        {
            Instance.Channel.InvokeMethod("TrackAppInboxOpened", ConverterUtils.SerializeInput(message));
        }

        public static void TrackAppInboxOpenedWithoutTrackingConsent(AppInboxMessage message)
        {
            Instance.Channel.InvokeMethod("TrackAppInboxOpenedWithoutTrackingConsent", ConverterUtils.SerializeInput(message));
        }

        public static void TrackInAppMessageClick(InAppMessage message, string? buttonText, string? buttonLink)
        {
            Dictionary<string, object?> data = new Dictionary<string, object?>
            {
                {"message", ConverterUtils.SerializeInput(message) },
                {"buttonText", buttonText },
                {"buttonLink", buttonLink }
            };
            Instance.Channel.InvokeMethod(
                "TrackInAppMessageClick",
                ConverterUtils.SerializeInput(data)
            );
        }

        public static void TrackInAppMessageClickWithoutTrackingConsent(InAppMessage message, string? buttonText, string? buttonLink)
        {
            Dictionary<string, object?> data = new Dictionary<string, object?>
            {
                {"message", ConverterUtils.SerializeInput(message) },
                {"buttonText", buttonText },
                {"buttonLink", buttonLink }
            };
            Instance.Channel.InvokeMethod(
                "TrackInAppMessageClickWithoutTrackingConsent",
                ConverterUtils.SerializeInput(data)
            );
        }

        public static void TrackInAppMessageClose(InAppMessage message, bool? isUserInteraction = null, string? buttonText = null)
        {
            Dictionary<string, object?> data = new Dictionary<string, object?>
            {
                {"message", ConverterUtils.SerializeInput(message) },
                {"isUserInteraction", isUserInteraction },
                {"buttonText", buttonText }
            };
            Instance.Channel.InvokeMethod(
                "TrackInAppMessageClose",
                ConverterUtils.SerializeInput(data)
            );
        }

        public static void TrackInAppMessageCloseWithoutTrackingConsent(InAppMessage message, bool? isUserInteraction = null, string? buttonText = null)
        {
            Dictionary<string, object?> data = new Dictionary<string, object?>
            {
                {"message", ConverterUtils.SerializeInput(message) },
                {"isUserInteraction", isUserInteraction },
                {"buttonText", buttonText }
            };
            Instance.Channel.InvokeMethod(
                "TrackInAppMessageCloseWithoutTrackingConsent",
                ConverterUtils.SerializeInput(data)
            );
        }

        /// <summary>
        /// Receives in-app message events (shown, click, close, error) and controls whether the SDK handles
        /// and tracks button actions. Replaces any previously set callback.
        /// </summary>
        public static void SetInAppMessageCallback(InAppMessageCallback callback)
        {
            var inputFlags = new Dictionary<string, bool>()
            {
                { "overrideDefaultBehavior", callback.OverrideDefaultBehavior },
                { "trackActions", callback.TrackActions }
            };
            Instance.Channel.InvokeMethodAsync(
                "SetInAppMessageActionCallback",
                ConverterUtils.SerializeInput(inputFlags),
                (result, exception) =>
                {
                    if (exception != null)
                    {
                        ThrowOrLog(exception);
                        return;
                    }
                    if (result == null)
                    {
                        Log("InAppMessageCallback got empty in app message data");
                        return;
                    }
                    try
                    {
                        DispatchInAppMessageAction(callback, result);
                    }
                    catch (Exception e)
                    {
                        ThrowOrLog(e);
                    }
                }
            );
        }

        /// <summary>Removes the in-app message callback; the SDK handles and tracks actions by default again.</summary>
        public static void RemoveInAppMessageCallback()
        {
            Instance.Channel.InvokeMethod("RemoveInAppMessageCallback", null);
        }

        private static void DispatchInAppMessageAction(InAppMessageCallback callback, string result)
        {
            var actionPayload = ConverterUtils.DeserializeOutput<InAppMessageAction>(result);
            if (actionPayload == null)
            {
                ThrowOrLog(BloomreachException.Common("Received In App message got invalid data"));
                return;
            }
            InAppMessage? message = null;
            if (actionPayload.Message != null)
            {
                var messageData = ConverterUtils.DeserializeOutput<IDictionary<string, object>>(actionPayload.Message);
                if (messageData != null)
                {
                    message = new InAppMessage(messageData);
                }
            }
            var button = actionPayload.ButtonText == null && actionPayload.ButtonLink == null
                ? null
                : new InAppMessageButton(actionPayload.ButtonText, actionPayload.ButtonLink);
            switch (actionPayload.Type)
            {
                case "error":
                    callback.InAppMessageError(message, actionPayload.ErrorMessage ?? "");
                    return;
                case "show" when message != null:
                    callback.InAppMessageShown(message);
                    return;
                case "action" when message != null:
                    callback.InAppMessageClickAction(message, button ?? new InAppMessageButton(null, null));
                    return;
                case "close" when message != null:
                case null when message != null:
                    callback.InAppMessageCloseAction(message, button, actionPayload.IsUserInteraction ?? false);
                    return;
                default:
                    ThrowOrLog(BloomreachException.Common($"Received In App message action '{actionPayload.Type}' got invalid message"));
                    return;
            }
        }

        private class LegacyInAppMessageActionCallback : InAppMessageCallback
        {
            private readonly Action<InAppMessage, string?, string?, bool> _listener;

            public LegacyInAppMessageActionCallback(
                bool overrideDefaultBehavior,
                bool trackActions,
                Action<InAppMessage, string?, string?, bool> listener
            ) : base(overrideDefaultBehavior, trackActions)
            {
                _listener = listener;
            }

            public override void InAppMessageClickAction(InAppMessage message, InAppMessageButton button) =>
                _listener.Invoke(message, button.Text, button.Url, true);

            public override void InAppMessageCloseAction(InAppMessage message, InAppMessageButton? button, bool interaction) =>
                _listener.Invoke(message, button?.Text, button?.Url, interaction);
        }

        [Obsolete("Use SetInAppMessageCallback(InAppMessageCallback), which also reports shown messages and errors.")]
        public static void SetInAppMessageActionCallback(
            bool overrideDefaultBehavior,
            bool trackActions,
            Action<InAppMessage, string?, string?, bool> listener
        )
        {
            SetInAppMessageCallback(new LegacyInAppMessageActionCallback(overrideDefaultBehavior, trackActions, listener));
        }

        public static Task<List<Consent>> FetchConsents()
        {
            return InvokeFetchMethod("FetchConsents", null, new List<Consent>());
        }

        public static Task<List<CustomerRecommendation>> FetchRecommendation(CustomerRecommendationOptions options)
        {
            return InvokeFetchMethod(
                "FetchRecommendation",
                ConverterUtils.SerializeInput(options),
                new List<CustomerRecommendation>()
            );
        }

        public static void TrackInAppContentBlockClick(string placeholderId, InAppContentBlockAction action, InAppContentBlock contentBlock)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "action", action },
                { "contentBlock", contentBlock },
            };
            Instance.Channel.InvokeMethod("TrackInAppContentBlockClick", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockClickWithoutTrackingConsent(string placeholderId, InAppContentBlockAction action, InAppContentBlock contentBlock)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "action", action },
                { "contentBlock", contentBlock },
            };
            Instance.Channel.InvokeMethod("TrackInAppContentBlockClickWithoutTrackingConsent", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockClose(string placeholderId, InAppContentBlock contentBlock)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "contentBlock", contentBlock },
            };
            Instance.Channel.InvokeMethod("TrackInAppContentBlockClose", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockCloseWithoutTrackingConsent(string placeholderId, InAppContentBlock contentBlock)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "contentBlock", contentBlock },
            };
            Instance.Channel.InvokeMethod("TrackInAppContentBlockCloseWithoutTrackingConsent", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockShown(string placeholderId, InAppContentBlock contentBlock)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "contentBlock", contentBlock },
            };
            Instance.Channel.InvokeMethod("TrackInAppContentBlockShown", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockShownWithoutTrackingConsent(string placeholderId, InAppContentBlock contentBlock)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "contentBlock", contentBlock },
            };
            Instance.Channel.InvokeMethod("TrackInAppContentBlockShownWithoutTrackingConsent", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "errorMessage", errorMessage },
            };
            if (contentBlock != null)
            {
                trackData["contentBlock"] = contentBlock;
            }
            Instance.Channel.InvokeMethod("TrackInAppContentBlockError", ConverterUtils.SerializeInput(trackData));
        }

        public static void TrackInAppContentBlockErrorWithoutTrackingConsent(string placeholderId, InAppContentBlock? contentBlock, string errorMessage)
        {
            var trackData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholderId },
                { "errorMessage", errorMessage },
            };
            if (contentBlock != null)
            {
                trackData["contentBlock"] = contentBlock;
            }
            Instance.Channel.InvokeMethod("TrackInAppContentBlockErrorWithoutTrackingConsent", ConverterUtils.SerializeInput(trackData));
        }

        internal static void ThrowOrLog(Exception exception)
        {
            Log(exception);
            if (!IsSafeMode())
            {
                throw exception;
            }
        }

        private static void Log(string message)
        {
            // TODO: log
            Console.WriteLine(message);
        }

        private static void Log(Exception exception)
        {
            // TODO: log
            Console.WriteLine(exception);
        }

        // For boolean operations a failure reported by the native side means "false", not an error
        private static void ApplyBoolResultToTask(TaskCompletionSource<bool> task, string? result, Exception? exception)
        {
            ApplyResultToTask(task, ConverterUtils.ToBool(result), exception is BloomreachException ? null : exception);
        }

        private static void ApplyResultToTask<T>(TaskCompletionSource<T> task, T resultOrDefault, Exception? exception)
        {
            if (exception == null || IsSafeMode())
            {
                task.TrySetResult(resultOrDefault);
            }
            else
            {
                task.TrySetException(exception);
            }
        }

        internal static Task<T> InvokeFetchMethod<T>(string methodName, string? data, T defaultResult)
        {
            var fetch = new TaskCompletionSource<T>();
            try
            {
                Instance.Channel.InvokeMethodAsync(methodName, data, (result, exception) =>
                {
                    ApplyResultToTask(
                        fetch,
                        ConverterUtils.DeserializeOutput<T>(result) ?? defaultResult,
                        exception
                    );
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
                fetch.SetResult(defaultResult);
            }
            return fetch.Task;
        }

        private static ButtonStyle BuildDefaultAppInboxButtonStyle()
        {
            return new ButtonStyle()
            {
                BackgroundColor = "#FF3F06CA",
                BorderRadius = "8",
                Enabled = true,
                ShowIcon = true,
                TextColor = "#FFFFFF",
                TextOverride = "Inbox",
                TextSize = "14",
                TextWeight = "normal"
            };
        }

        private void MergeAppInboxStyle(ButtonStyle? source)
        {
            if (source == null)
            {
                return;
            }
            var target = this.AppInboxButtonStyle;
            target.TextOverride = source.TextOverride ?? target.TextOverride;
            target.TextColor = source.TextColor ?? target.TextColor;
            target.BackgroundColor = source.BackgroundColor ?? target.BackgroundColor;
            target.ShowIcon = source.ShowIcon ?? target.ShowIcon;
            target.TextSize = source.TextSize ?? target.TextSize;
            target.Enabled = source.Enabled ?? target.Enabled;
            target.BorderRadius = source.BorderRadius ?? target.BorderRadius;
            target.TextWeight = source.TextWeight ?? target.TextWeight;
        }
    }
}

