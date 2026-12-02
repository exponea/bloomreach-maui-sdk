using System;
using System.Collections.Generic;

namespace Bloomreach
{
    public class Configuration
    {

        public Configuration(string projectToken, string authorization, string baseUrl)
        {
            ProjectToken = projectToken;
            Authorization = authorization;
            BaseUrl = baseUrl;
        }

        /// <summary>
        /// Creates a configuration for an event stream (Data Hub) integration. Requests are authorized per customer
        /// with SDK auth tokens (JWT): pass one with <see cref="Customer.WithSdkAuthToken"/> when identifying,
        /// or later with <see cref="BloomreachSDK.SetSdkAuthToken"/>.
        /// </summary>
        /// <param name="streamId">ID of the event stream.</param>
        /// <param name="baseUrl">API base URL; defaults to <c>https://api.exponea.com</c>.</param>
        public static Configuration ForStream(string streamId, string baseUrl = "https://api.exponea.com")
        {
            return new Configuration("", "", baseUrl) { StreamId = streamId };
        }

        /// <summary>
        /// Event stream ID. When set, the SDK uses the stream integration and ignores
        /// <see cref="ProjectToken"/>, <see cref="Authorization"/> and <see cref="ProjectRouteMap"/>.
        /// </summary>
        public string? StreamId { get; set; }

        public string ProjectToken { get; set; }
        public string Authorization { get; set; }
        public string BaseUrl { get; set; }
        public IDictionary<EventType, IList<Project>>? ProjectRouteMap { get; set; }
        public int? MaxTries { get; set; }
        public double? SessionTimeout { get; set; }
        public bool? AutomaticSessionTracking { get; set; }
        public Dictionary<string, Object>? DefaultProperties { get; set; }
        public TokenTrackFrequency TokenTrackFrequency { get; set; } = TokenTrackFrequency.OnTokenChange;
        public HttpLoggingLevel? HttpLoggingLevel { get; set; }
        // ReSharper disable once InconsistentNaming
        public double? CampaignTTL { get; set; }
        public bool AllowDefaultCustomerProperties { get; set; } = true;
        public bool AdvancedAuthEnabled { get; set; }
        public bool AutomaticPushNotification { get; set; } = true;
        public string? PushIcon { get; set; }
        public int? PushAccentColor { get; set; }
        /// <summary>
        /// Android: push accent color as "red, green, blue, alpha" (0-255 each), e.g. "161, 226, 200, 220".
        /// Overrides <see cref="PushAccentColor"/>.
        /// </summary>
        public string? PushAccentColorRGBA { get; set; }
        /// <summary>
        /// Android: name of a color resource used as push accent color. Overrides <see cref="PushAccentColor"/>.
        /// </summary>
        public string? PushAccentColorName { get; set; }
        /// <summary>
        /// Android: allows cookies in WebViews used by in-app messages, content blocks and App Inbox. Native default is false.
        /// </summary>
        public bool? AllowWebViewCookies { get; set; }
        public string? PushChannelName { get; set; }
        public string? PushChannelDescription { get; set; }
        public string? PushChannelId { get; set; }
        public int? PushNotificationImportance { get; set; }
        // ReSharper disable once InconsistentNaming
        public bool? RequirePushAuthorization { get; set; }
        public string? AppGroup { get; set; }
        public List<string>? InAppContentBlockPlaceholdersAutoLoad { get; set; }
        /// <summary>
        /// With manual session tracking, whether calling <c>TrackSessionStart</c> again tracks <c>session_end</c> for
        /// the session that is still open. Native default is true.
        /// </summary>
        public bool? ManualSessionAutoClose { get; set; }
        /// <summary>
        /// Identifies the application for push notification tokens when several apps share a project.
        /// Native default is "default-application".
        /// </summary>
        public string? ApplicationId { get; set; }
        /// <summary>
        /// Generates a new device ID when <c>Anonymize</c> is called. Native default is false.
        /// </summary>
        public bool? RegenerateDeviceIdOnAnonymize { get; set; }
    }
}

