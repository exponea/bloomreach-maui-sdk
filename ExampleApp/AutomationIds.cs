namespace ExampleApp;

/// <summary>
/// Automation IDs shared with the other Bloomreach example apps (see the React Native example's AutomationIds.ts),
/// so UI tests can drive all example apps the same way.
/// </summary>
public static class AutomationIds
{
    public const string AuthTitle = "lbl_auth_title";
    public const string AuthModeProject = "btn_auth_mode_project";
    public const string AuthModeStream = "btn_auth_mode_stream";
    public const string AuthProjectToken = "fld_auth_project_token";
    public const string AuthAuthorizationToken = "fld_auth_authorization_token";
    public const string AuthAdvancedAuth = "fld_auth_advanced_auth";
    public const string AuthStreamId = "fld_auth_stream_id";
    public const string AuthJwtKeyId = "fld_auth_jwt_key_id";
    public const string AuthJwtSecret = "fld_auth_jwt_secret";
    public const string AuthRegisteredId = "fld_auth_registered_id";
    public const string AuthApiUrl = "fld_auth_api_url";
    public const string AuthApplicationId = "fld_auth_application_id";
    public const string AuthStart = "btn_auth_start";
    public const string AuthClearLocalData = "btn_auth_clear_local_data";

    public const string StatusSdkIndicator = "status_sdk_indicator";
    public const string OpenLogs = "btn_open_logs";
    public const string OpenStatus = "btn_open_status";
    public const string NavFetching = "btn_nav_fetching";
    public const string NavTracking = "btn_nav_tracking";
    public const string NavFlushing = "btn_nav_flushing";
    public const string NavAnonymize = "btn_nav_anonymize";
    public const string NavContentBlocks = "btn_nav_content_blocks";

    public const string FetchConsents = "btn_fetch_consents";
    public const string FetchRecommendations = "btn_fetch_recommendations";
    public const string FetchSegments = "btn_fetch_segments";
    public const string OpenInbox = "btn_open_inbox";
    public const string ClearResult = "btn_clear_result";
    public const string FetchResult = "lbl_fetch_result";
    public const string RecommendationId = "fld_recommendation_id";

    public const string CookieId = "lbl_cookie_id";
    public const string IdentifyCustomer = "btn_identify_customer";
    public const string SetAuthToken = "btn_set_auth_token";
    public const string TrackCustomEvent = "btn_track_custom_event";
    public const string TrackPayment = "btn_track_payment";
    public const string TrackPageView = "btn_track_page_view";
    public const string RequestPush = "btn_request_push";
    public const string TrackFcmToken = "btn_track_fcm_token";
    public const string TrackPushDelivered = "btn_track_push_delivered";
    public const string TrackPushClicked = "btn_track_push_clicked";

    public const string IdentifyAttrName = "fld_identify_attr_name";
    public const string IdentifyAttrValue = "fld_identify_attr_value";
    public const string IdentifyAddAttr = "btn_identify_add_attr";
    public const string IdentifyAttrsJson = "lbl_identify_attrs_json";
    public const string Identify = "btn_identify";
    public const string IdentifyAuth = "btn_identify_auth";
    public const string IdentifyHardIdKey = "fld_identify_hard_id_key";
    public const string IdentifyHardIdValue = "fld_identify_hard_id_value";
    public const string IdentifyHardIdAdd = "btn_identify_hard_id_add";
    public const string IdentifyCancel = "btn_identify_cancel";

    public const string InAppPreset = "sel_inapp_preset";
    public const string InAppPresetSelectedLabel = "lbl_inapp_preset_selected";
    public const string EventName = "fld_event_name";
    public const string EventAttrName = "fld_event_attr_name";
    public const string EventAttrValue = "fld_event_attr_value";
    public const string EventAddAttr = "btn_event_add_attr";
    public const string EventPropsJson = "lbl_event_props_json";
    public const string TrackEvent = "btn_track_event";

    public const string TabFlushMode = "tab_flush_mode";
    public const string TabFlushPeriod = "tab_flush_period";
    public const string TabLogLevel = "tab_log_level";
    public const string GetFlushMode = "btn_get_flush_mode";
    public const string CurrentFlushMode = "lbl_current_flush_mode";
    public const string FlushModeImmediate = "btn_flush_mode_immediate";
    public const string FlushModePeriod = "btn_flush_mode_period";
    public const string FlushModeAppClose = "btn_flush_mode_app_close";
    public const string FlushModeManual = "btn_flush_mode_manual";
    public const string GetFlushPeriod = "btn_get_flush_period";
    public const string CurrentFlushPeriod = "lbl_current_flush_period";
    public const string FlushPeriod30 = "btn_flush_period_30";
    public const string FlushPeriod60 = "btn_flush_period_60";
    public const string FlushData = "btn_flush_data";
    public const string GetLogLevel = "btn_get_log_level";
    public const string CurrentLogLevel = "lbl_current_log_level";
    public const string LogOff = "btn_log_off";
    public const string LogError = "btn_log_error";
    public const string LogWarn = "btn_log_warn";
    public const string LogInfo = "btn_log_info";
    public const string LogDebug = "btn_log_debug";
    public const string LogVerbose = "btn_log_verbose";

    public const string Anonymize = "btn_anonymize";
    public const string StopIntegration = "btn_stop_integration";

    public const string ToggleCarousels = "btn_toggle_carousels";
    public const string CbTabClassic = "cb_tab_classic";
    public const string CbTabRuntimeLab = "cb_tab_runtime_lab";
    public const string CbPlaceholderExampleTop = "cb_placeholder_example_top";
    public const string CbPlaceholderExamplePlatform = "cb_placeholder_example_platform";
    public const string CbPlaceholderExampleList = "cb_placeholder_example_list";
    public const string CbCarouselDefault = "cb_carousel_default";
    public const string CbCarouselFiltered = "cb_carousel_filtered";
    public const string CbCarouselPlatform = "cb_carousel_platform";
    public const string CarouselStatus = "lbl_carousel_status";
    public const string CbRuntimePrefetch = "btn_cb_runtime_prefetch";
    public const string CbRuntimeAvailability = "btn_cb_runtime_availability";
    public const string CbRuntimeInvalidate = "btn_cb_runtime_invalidate";
    public const string CbRuntimeLogout = "btn_cb_runtime_logout";
    public const string CbRuntimeStatus = "lbl_cb_runtime_status";

    public const string LogsCopy = "btn_logs_copy";
    public const string LogsClear = "btn_logs_clear";
    public const string LogsClose = "btn_logs_close";
    public const string LogsFilterAll = "btn_logs_filter_all";
    public const string LogsFilterVerbose = "btn_logs_filter_verbose";
    public const string LogsFilterDebug = "btn_logs_filter_debug";
    public const string LogsFilterInfo = "btn_logs_filter_info";
    public const string LogsFilterWarn = "btn_logs_filter_warn";
    public const string LogsFilterError = "btn_logs_filter_error";
    public const string ListLogs = "list_logs";
    public const string LogsEmpty = "lbl_logs_empty";
}
