---
title: Project mapping for MAUI SDK
slug: maui-sdk-project-mapping
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-setup
content:
  excerpt: Route Bloomreach MAUI SDK events to multiple projects. Configure ProjectRouteMap to track specific event types into different projects in your MAUI app.
---

The SDK can track specified event types into multiple projects.

In the SDK [configuration](https://documentation.bloomreach.com/engagement/docs/maui-sdk-configuration), you can optionally specify `ProjectRouteMap`. It's a map of event types and the projects into which you want to track those events. A project is identified by its base URL, project token, and authorization token.

The SDK always tracks events into both the default project and the project(s) specifically mapped to the event type.

## Event types

You can use the following event types (defined in [`EventType.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/BloomreachSDK/Lib/Models/EventType.cs)) in the project mapping:

| Event type      | Description |
| ----------------| ----------- |
| `Install`       | Fired once when the app is first installed. |
| `SessionStart`  | Used to mark the start of a session, typically when an app comes to the foreground. |
| `SessionEnd`    | Used to mark the end of a session, typically when an app goes to background. |
| `TrackEvent`    | Custom event tracking is used to report any custom events that you want. |
| `TrackCustomer` | Tracking of customers is used to identify a current customer by some identifier. |
| `Payment`       | Virtual and hard payments can be tracked to better measure conversions, for example. |
| `PushToken`     | Tracks the device's push notification token in `notification_state` events. Android only: on iOS, the SDK tracks these events only into the default project. |
| `PushDelivered` | Tracks that a push notification has been delivered. |
| `PushOpened`    | Tracks that a push notification has been opened. |
| `CampaignClick` | Tracks that a campaign button has been clicked. |
| `Banner`        | Tracks in-app message and in-app content block events. |

## Example project mapping

To track "push notification opened" events to projects `project-a` and `project-b`, configure the `ProjectRouteMap` in the configuration object as follows:

```csharp
var config = new Configuration("default-project", "default-api-key", "https://api.exponea.com");

config.ProjectRouteMap = new Dictionary<EventType, IList<Project>>() {
    {
        EventType.PushOpened,
            new List<Project>() {
                new Project(
                    projectToken: "project-a",
                    authorization: "api-key-a",
                    baseUrl: "https://api.exponea.com"
                ),
                new Project(
                    projectToken: "project-b",
                    authorization: "api-key-b",
                    baseUrl: "https://api.exponea.com"
                )
            }
    }
};
```

When a push notification is opened, the SDK tracks the event three times with the same parameters, in different projects. You see the same event in the projects `default-project`, `project-a`, and `project-b`.
