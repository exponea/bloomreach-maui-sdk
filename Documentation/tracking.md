---
title: Tracking for MAUI SDK
slug: maui-sdk-tracking
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Track customers and events using the MAUI SDK
---

You can track events in {user.mkg} to learn more about your app’s usage patterns and to segment your customers by their interactions.

By default, the SDK tracks certain events automatically, including:

* Installation (after app installation and after invoking [anonymize](#anonymize))
* User session start and end
* Banner event for showing an in-app message or content block

Additionally, you can track any custom event relevant to your business.

> 📘
>
> Also see [Mobile SDK tracking FAQ](https://support.bloomreach.com/hc/en-us/articles/18153058904733-Mobile-SDK-tracking-FAQ) at {user.br} Support Help Center.

## Events

### Track event

Use the `TrackEvent` method with an `Event` object as an argument to track any custom event type relevant to your business.

You can use any name for a custom event type. We recommended using a descriptive and human-readable name.

Refer to the [Custom events](https://documentation.bloomreach.com/engagement/docs/custom-events) documentation for an overview of commonly used custom events.

#### Arguments

| Name                 | Type            | Description |
| -------------------- | ----------------| ----------- |
| evt **(required)**   | [Event](#event) | Event object. |
| timestamp            | double?         | Unix timestamp (in seconds) specifying when the event was tracked. The default value is the current time. |

##### Event

| Name                | Type                        | Description |
| --------------------| --------------------------- | ----------- |
| Name **(required)** | String                      | Name of the event type, for example `screen_view`. |
| Attributes          | Dictionary<string, object?> | Dictionary of event properties. |

#### Examples

Imagine you want to track which screens a customer views. You can create a custom event `screen_view` for this.

First, create an `Event` with the name and a dictionary of properties you want to track with this event. In our example, you want to track the name of the screen, so you include a property `screen_name` along with any other relevant properties:

```cs
var evt = new Event("screen_view") { ["screen_name"] = "dashboard", ["other_property"] = 123.45 };
```

Pass the event object to `TrackEvent` as follows:

```cs
Bloomreach.BloomreachSDK.TrackEvent(evt);
```

The second example below shows how you can use a nested structure for complex properties if needed:

```cs
var properties = new Dictionary<string, object?>
{
    ["purchase_status"] = "success",
    ["product_list"] = new object[] {
        new Dictionary<string, object>
        {
            ["product_id"] = "abc123",
            ["quantity"] = 2
        },
        new Dictionary<string, object>
        {
            ["product_id"] = "abc456",
            ["quantity"] = 1
        },
    },
    ["total_price"] = 7.99
};

var evt = new Event("purchase");
evt.Attributes = properties;
Bloomreach.BloomreachSDK.TrackEvent(evt);
```

If the event happened earlier, pass its time as a Unix timestamp in seconds:

```cs
var fiveMinutesAgo = DateTimeOffset.UtcNow.AddMinutes(-5).ToUnixTimeMilliseconds() / 1000.0;
Bloomreach.BloomreachSDK.TrackEvent(new Event("screen_view") { ["screen_name"] = "dashboard" }, fiveMinutesAgo);
```

## Customers

[Identifying your customers](https://documentation.bloomreach.com/engagement/docs/customer-identification) allows you to track them across devices and platforms, improving the quality of your customer data.

Without identification, events are tracked for an anonymous customer, only identified by a cookie. Once the customer is identified by a hard ID, these events will be transferred to a newly identified customer.

> 👍
>
> Keep in mind that, while an app user and a customer record can be related by a soft or hard ID, they are separate entities, each with their own lifecycle. Take a moment to consider how their lifecycles relate and when to use [identify](#identify) and [anonymize](#anonymize).

### Identify

Use the `IdentifyCustomer` method with a `Customer` object as an argument to identify a customer using their unique [hard ID](https://documentation.bloomreach.com/engagement/docs/customer-identification#hard-ids).

The default hard ID is `registered` and its value is typically the customer's email address. However, your {user.mkg} project may define a different hard ID.

Optionally, you can track additional customer properties such as first and last names, age, etc.

> ❗️
>
> Although it's possible to use `IdentifyCustomer` with a [soft ID](https://documentation.bloomreach.com/engagement/docs/customer-identification#soft-ids), developers should use caution when doing this. In some cases (for example, after using `Anonymize`) this can unintentionally associate the current user with an incorrect customer profile.
>
> The SDK stores data, including customer hard ID, in a local cache on the device. Removing the hard ID from the local cache requires calling [anonymize](#anonymize) in the app.
> If the customer profile is anonymized or deleted in the {user.mkg} web app, subsequent initialization of the SDK in the app can cause the customer profile to be reidentified or recreated from the locally cached data.

#### Arguments

| Name                     | Type                  | Description |
| ------------------------ | --------------------- | ----------- |
| customer **(required)**  | [Customer](#customer) | Customer object. |

##### Customer

| Name                       | Type                        | Description |
| ---------------------------| --------------------------- | ----------- |
| CustomerIds **(required)** | Dictionary<String, String>  | Dictionary of customer unique identifiers. Only identifiers defined in the {user.mkg} project are accepted. |
| Properties                 | Dictionary<string, object?> | Dictionary of customer properties. |

#### Examples

First, create a `Customer` object containing at least the customer's hard ID and, optionally, a dictionary with additional customer properties:

```cs
var customer = new Customer("jane.doe@example.com").
    WithProperties(new Dictionary<string, object>
    {
        ["first_name"] = "Jane",
        ["last_name"] = "Doe",
        ["age"] = 32
    });
```

Pass the customer object to `IdentifyCustomer()`:

```cs
Bloomreach.BloomreachSDK.IdentifyCustomer(customer);
```

If you only want to update the customer ID without any additional properties, you can leave out those out:

```cs
var customer = new Customer("jane.doe@example.com");
Bloomreach.BloomreachSDK.IdentifyCustomer(customer);
```

### Anonymize

Use the `anonymize()` method to delete all information stored locally and reset the current SDK state. A typical use case for this is when the user signs out of the app.

Invoking this method will cause the SDK to:

* Remove the push notification token for the current customer from local device storage and the customer profile in {user.mkg}.
* Clear local repositories and caches, excluding tracked events.
* Track a new session start if `automaticSessionTracking` is enabled.
* Create a new customer record in {user.mkg} (a new `cookie` soft ID is generated).
* Assign the previous push notification token to the new customer record.
* Preload in-app messages, in-app content blocks, and App Inbox for the new customer.
* Track a new `installation` event for the new customer.

You can also use the `Anonymize` method to switch to a different {user.mkg} project. The SDK will then track events to a new customer record in the new project, similar to the first app session after installation on a new device.

> ❗️ Avoid anonymous events on logout
>
> `Anonymize` creates a new anonymous customer profile and tracks subsequent events against it. If you don't want to track events against an unidentified profile, call [`StopIntegration`](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#stop-the-sdk-integration) on logout instead: unlike `Anonymize`, it doesn't create a new anonymous profile. This is especially relevant for event stream integrations with [SDK auth tokens](https://documentation.bloomreach.com/engagement/docs/maui-sdk-authorization#event-streams-and-sdk-auth-tokens) on a stream that accepts only signed requests.

#### Examples

```cs
Bloomreach.BloomreachSDK.Anonymize();
```

Switch to a different project:

```cs
 Bloomreach.BloomreachSDK.Anonymize(
    new Project(
        "YOUR_PROJECT_TOKEN",
        "YOUR_API_KEY",
        "https://api.exponea.com"
    )
);
```

Switch to a different project and set its [project mapping](https://documentation.bloomreach.com/engagement/docs/maui-sdk-project-mapping) with the `projectMapping` argument:

```cs
Bloomreach.BloomreachSDK.Anonymize(
    new Project("YOUR_PROJECT_TOKEN", "YOUR_API_KEY", "https://api.exponea.com"),
    new Dictionary<EventType, IList<Project>>
    {
        {
            EventType.Payment,
            new List<Project> { new Project("PAYMENTS_PROJECT_TOKEN", "PAYMENTS_API_KEY", "https://api.exponea.com") }
        }
    }
);
```

Switch to an event stream ({user.dh}); project mappings don't apply to streams. Without a base URL, the SDK uses its default `https://api.exponea.com`, not the base URL of the current integration, so pass your base URL if you use a custom one:

```cs
Bloomreach.BloomreachSDK.AnonymizeToStream("YOUR_STREAM_ID");
Bloomreach.BloomreachSDK.AnonymizeToStream("YOUR_STREAM_ID", "YOUR_API_BASE_URL");
```

### Get the customer cookie

Without a hard ID, the SDK tracks the customer by a cookie soft ID. Use `GetCustomerCookie` to get the cookie of the current customer, for example to share the customer's identity with a web view. Call it after you configure the SDK:

```cs
string? cookie = Bloomreach.BloomreachSDK.GetCustomerCookie();
```

The cookie stays the same when you identify the customer with a hard ID. `Anonymize` replaces it with a new one. `StopIntegration` and `ClearLocalCustomerData` delete it, and the SDK creates a new one when you configure it again.

## Sessions

The SDK tracks sessions automatically by default, producing two events: `session_start` and `session_end`.

The session represents the actual time spent in the app. It starts when the application is launched and ends when it goes into the background. If the user returns to the app before the session times out, the application will continue the current session.

The default session timeout is 60 seconds. Set `SessionTimeout` in the [SDK configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration) to specify a different timeout.

After configuring the SDK, you can read and change the session timeout and turn automatic session tracking on or off at runtime:

```cs
Bloomreach.BloomreachSDK.SetSessionTimeout(TimeSpan.FromSeconds(120));
TimeSpan timeout = Bloomreach.BloomreachSDK.GetSessionTimeout();

Bloomreach.BloomreachSDK.SetAutomaticSessionTracking(false);
bool automatic = Bloomreach.BloomreachSDK.IsAutomaticSessionTracking();
```

On iOS, `SetSessionTimeout` also turns automatic session tracking on: the native iOS SDK sets the timeout only together with automatic session tracking.

### Track session manually

To disable automatic session tracking, set `AutomaticSessionTracking` to `false` in the [SDK configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration).

Use the `TrackSessionStart` and `TrackSessionEnd` methods to track sessions manually. If you call `TrackSessionStart` while a session is still open, the SDK first tracks `session_end` for it, unless you set `ManualSessionAutoClose` to `false` in the configuration.

#### Examples

```cs
Bloomreach.BloomreachSDK.TrackSessionStart();
```

```cs
Bloomreach.BloomreachSDK.TrackSessionEnd();
```

## Payments

The SDK provides a convenience method `TrackPaymentEvent` to help you track information about a payment for a product or service within the application.

### Track payment event

Use the `TrackPaymentEvent` method to track payments. To support multiple platforms and use-cases, the SDK defines a map of properties that contains basic information about the purchase.

#### Arguments

| Name                   | Type                | Description |
|------------------------|-------------------- |-------------|
| payment **(required)** | [Payment](#payment) | Map of payment properties. |
| timestamp              | double?             | Unix timestamp (in seconds) specifying when the payment took place. |

#### Payment

| Name                    | Type    | Description |
| ------------------------| ------- | ----------- |
| value **(required)**    | double  | The total purchase value. |
| currency **(required)** | string  | The currency in which the purchase was made. |
| system                  | string? | |
| productId               | string? | |
| productTitle            | string? | |
| receipt                 | string? | |

#### Examples

```cs
Bloomreach.BloomreachSDK.TrackPaymentEvent(new Payment(
    12.34,
    "EUR",
    "CardHolder",
    "abcd1234",
    "Best product",
    "INV_12345"
));
```


## Default properties

You can [configure](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration) default properties to be tracked with every event. Note that the value of a default property will be overwritten if the tracking event has a property with the same key.

```csharp
var config = new Configuration("YOUR_PROJECT_TOKEN", "YOUR_API_KEY", "YOUR_API_BASE_URL")
{
    DefaultProperties = new Dictionary<string, object>
    {
        { "thisIsADefaultStringProperty", "This is a default string value" },
        { "thisIsADefaultIntProperty", 1 },
        { "thisIsADefaultDoubleProperty", 12.53623 }
    }
};
Bloomreach.BloomreachSDK.Configure(config);
```

After initializing the SDK, you can change the default properties using the method `SetDefaultProperties`.

```cs
Bloomreach.BloomreachSDK.SetDefaultProperties(new Dictionary<string, object>()
{
    { "thisIsADefaultStringProperty", "This is a default string value" },
    { "thisIsADefaultIntProperty", 1},
    { "thisIsADefaultDoubleProperty", 12.53623}

});
```

`SetDefaultProperties` replaces all default properties. To read the current ones, use `GetDefaultProperties`:

```cs
IDictionary<string, object> defaultProperties = Bloomreach.BloomreachSDK.GetDefaultProperties();
```