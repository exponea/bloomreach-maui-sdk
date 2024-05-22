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

        public static void SetCheckPushSetup(bool enable)
        {
            Instance.Channel.InvokeMethod("SetCheckPushSetup", ConverterUtils.SerializeInput(enable));
        }

        public static bool GetCheckPushSetup()
        {
            string? result = Instance.Channel.InvokeMethod("GetCheckPushSetup", null);
            return ConverterUtils.ToBool(result);
        }

        public static void Configure(Configuration config)
        {
            Instance.Channel.InvokeMethod("Configure", ConverterUtils.SerializeInput(config));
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
                    ApplyResultToTask(flush, ConverterUtils.ToBool(result), exception);
                });
            }
            catch (Exception e)
            {
                ThrowOrLog(e);
                flush.SetResult(false);
            }
            return flush.Task;
        }

        public static FlushMode GetFlushMode()
        {
            string? result = Instance.Channel.InvokeMethod("GetFlushMode", null);
            if (result == null)
            {
                return FlushMode.Unknown;
            }
            switch (result.ToLower()) {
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
                    periodMillis = Convert.ToInt64(result);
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
            switch (result.ToLower())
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
                    timeoutMillis = Convert.ToInt64(result);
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
            switch (result.ToLower())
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
            var hexArray = bytes.Select(b => b.ToString("X2")).ToArray();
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
                    ApplyResultToTask(permissionRequest, ConverterUtils.ToBool(result), exception);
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
                    var rawPayload = ConverterUtils.DeserializeOutput<Dictionary<string, string>>(result);
                    if (rawPayload == null)
                    {
                        ThrowOrLog(BloomreachException.Common("ReceivedPushCallback got invalid notification data"));
                        return;
                    }
                    var payload = NotificationPayload.Parse(rawPayload);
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

        public static AppInboxButton? GetAppInboxButton()
        {
            return GetAppInboxNativeButton() == null ? null : new AppInboxButton();
        }

        internal static object? GetAppInboxNativeButton()
        {
            return Instance.Channel.InvokeUiMethod("GetAppInboxButton", null);
        }

        internal static object? GetInAppContentBlocksPlaceholder(string placeholer, bool invokeDefault, Action<InAppContentBlockNativeData> action)
        {
            var configurationData = new Dictionary<string, object>()
            {
                { "placeholderId", placeholer },
                { "invokeDefault", invokeDefault }
            };
            return Instance.Channel.InvokeAsyncMethodForUIWithMethod(
                "GetInAppContentBlocksPlaceholder",
                ConverterUtils.SerializeInput(configurationData),
                (nativeActionResult, exception) => {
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
                    ApplyResultToTask(request, ConverterUtils.ToBool(result), exception);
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

        public static void TrackInAppMessageClick(InAppMessage message, string buttonText, string buttonLink)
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

        public static void TrackInAppMessageClickWithoutTrackingConsent(InAppMessage message, string buttonText, string buttonLink)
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

        public static void TrackInAppMessageClose(InAppMessage message, bool? isUserInteraction = null)
        {
            Dictionary<string, object?> data = new Dictionary<string, object?>
            {
                {"message", ConverterUtils.SerializeInput(message) },
                {"isUserInteraction", isUserInteraction }
            };
            Instance.Channel.InvokeMethod(
                "TrackInAppMessageClose",
                ConverterUtils.SerializeInput(data)
            );
        }

        public static void TrackInAppMessageCloseWithoutTrackingConsent(InAppMessage message, bool? isUserInteraction = null)
        {
            Dictionary<string, object?> data = new Dictionary<string, object?>
            {
                {"message", ConverterUtils.SerializeInput(message) },
                {"isUserInteraction", isUserInteraction }
            };
            Instance.Channel.InvokeMethod(
                "TrackInAppMessageCloseWithoutTrackingConsent",
                ConverterUtils.SerializeInput(data)
            );
        }

        public static void SetInAppMessageActionCallback(
            bool overrideDefaultBehavior,
            bool trackActions,
            Action<InAppMessage, string?, string?, bool> listener
        )
        {
            var inputFlags = new Dictionary<string, bool>()
            {
                { "overrideDefaultBehavior", overrideDefaultBehavior },
                { "trackActions", trackActions }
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
                        Log("ReceivedPushCallback got empty in app message data");
                        return;
                    }
                    try
                    {
                        var actionPayload = ConverterUtils.DeserializeOutput<InAppMessageAction>(result);
                        if (actionPayload?.Message == null)
                        {
                            ThrowOrLog(BloomreachException.Common("Received In App message got invalid data"));
                            return;
                        }
                        var messageData = ConverterUtils.DeserializeOutput<IDictionary<string, object>>(actionPayload.Message);
                        if (messageData == null)
                        {
                            ThrowOrLog(BloomreachException.Common("Received In App message got invalid message"));
                            return;
                        }
                        var message = new InAppMessage(messageData);
                        listener.Invoke(message, actionPayload.ButtonText, actionPayload.ButtonLink, actionPayload.IsUserInteraction ?? false);
                    }
                    catch (Exception e)
                    {
                        ThrowOrLog(e);
                    }
                }
            );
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
        
        private static Task<T> InvokeFetchMethod<T>(string methodName, string? data, T defaultResult)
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

