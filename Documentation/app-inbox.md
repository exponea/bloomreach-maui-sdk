---
title: App Inbox for MAUI SDK
slug: maui-sdk-app-inbox
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Add an App Inbox button to your MAUI app with the Bloomreach MAUI SDK. Localize and style the inbox, fetch messages with the data API, and track inbox events.
---

The App Inbox feature adds a mobile communication channel directly in the app. The App Inbox can receive messages sent by campaigns and store mobile push notifications for a defined period.

The SDK can only fetch App Inbox messages if the current app user has a customer profile identified by a [hard ID](https://documentation.bloomreach.com/engagement/docs/customer-identification#hard-ids).

To create and send App Inbox messages in the {user.mkg} web app, see the [App Inbox](https://documentation.bloomreach.com/engagement/docs/app-inbox) documentation.

> 📘 Note
>
> App Inbox is a separate module that can be enabled on request in your {user.mkg} account by your {user.br} CSM.

## Integrate the App Inbox

Integrate the App Inbox through a button provided by the SDK. The button opens the App Inbox messages list view.

![App Inbox button](https://raw.githubusercontent.com/exponea/bloomreach-maui-sdk/main/Documentation/images/app-inbox-button.png)

You can add the button anywhere in your app. For example:

```xml
<!-- Somewhere in your layout -->
<StackLayout x:Name="AppInboxButtonHere"/>
```

```cs
if (Bloomreach.BloomreachSDK.IsConfigured() && Bloomreach.BloomreachSDK.GetAppInboxButton() is { } button)
{
    AppInboxButtonHere.Children.Add(button);
}
```

Add the button once the SDK is configured. `GetAppInboxButton` returns `null` if the native button isn't available.

The App Inbox button registers a click action that shows the App Inbox list screen.

No further steps are required to integrate the App Inbox. Optionally, you can [customize](#customize-app-inbox) the App Inbox to your needs.

> 📘 Note
>
> For a reference implementation, see `UpdateStatus` in [`FetchingPage.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/ExampleApp/Pages/FetchingPage.cs) in the [example app](https://documentation.bloomreach.com/engagement/docs/maui-sdk-example-app). It adds the button once `IsConfigured` returns `true`.

## Default App Inbox behavior

The SDK fetches and displays the App Inbox automatically as follows:

1. Display a button to access the App Inbox messages list view (integration by developer).
2. Display a messages list view. Display each item with:
   - Flag indicating whether the message is read or unread.
   - Delivery time in human-readable form (for example, `2 hours ago`).
   - Single-lined title of the message (ended by `...` for longer values).
   - Two-lined content of the message (ended by `...` for longer values).
   - Squared image if the message contains any.
   - Loading progress indicator of the list.
   - Empty Inbox title and message in case there are no messages.
   - Error title and description in case of an error loading the list.
3. Call `Bloomreach.BloomreachSDK.TrackAppInboxOpened` when the user clicks on a list item and mark the message as read automatically.
4. Display a message detail view that contains:
   - Large squared image (or a gray placeholder if the message doesn't contain an image).
   - Delivery time in human-readable form (for example, `2 hours ago`).
   - Full title of the message.
   - Full content of the message.
   - A button for each action in the message that opens a browser link or invokes a universal link. No button is displayed for an action that opens the current app.
5. Call `Bloomreach.BloomreachSDK.TrackAppInboxClick` automatically when the user clicks a button in the message detail view.

![App Inbox messages list view and message detail view](https://files.readme.io/0c8bac7-app-inbox-maui.png)

> 🚧 Important
>
> The tracking consent feature may affect the behavior of `TrackAppInboxOpened` and `TrackAppInboxClick`. When enabled, it requires explicit consent for tracking. For details, see [Tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent).

## Customize App Inbox

The App Inbox works out of the box once you integrate the button in your app. You can customize it to your app's requirements.

### Localization

The SDK provides the following UI labels in English for the App Inbox list and detail screens. You can modify these or add localized labels by defining customized strings.

For Android, add to your `strings.xml` files:

```xml
<string name="exponea_inbox_title">Inbox</string>
<string name="exponea_inbox_defaultTitle">Inbox message</string>
<string name="exponea_inbox_emptyTitle">Empty Inbox</string>
<string name="exponea_inbox_emptyMessage">You have no messages yet.</string>
<string name="exponea_inbox_errorTitle">Something went wrong :(</string>
<string name="exponea_inbox_errorMessage">We could not retrieve your messages.</string>
<string name="exponea_inbox_mainActionTitle">See more</string>
```

For iOS, add to your `Localizable.strings` files:

```text
"exponea.inbox.title" = "Inbox";
"exponea.inbox.emptyTitle" = "Empty Inbox";
"exponea.inbox.emptyMessage" = "You have no messages yet.";
"exponea.inbox.errorTitle" = "Something went wrong :(";
"exponea.inbox.errorMessage" = "We could not retrieve your messages.";
"exponea.inbox.defaultTitle" = "Message";
"exponea.inbox.mainActionTitle" = "See more";
```

These strings don't change the App Inbox button. Its label is `Inbox` by default. To change the label, set `TextOverride` in the `AppInboxButton` style. For details, see [Customize UI styles](#customize-ui-styles). The button takes its style when you create it, so call `SetAppInboxProvider` before `GetAppInboxButton`.

### Customize UI styles

The App Inbox screens are designed to satisfy most customers' needs, but they may not fit the design of your app. You can customize colors and text styles through configuration.

```cs
Bloomreach.BloomreachSDK.SetAppInboxProvider(new AppInboxStyle()
  {
      AppInboxButton = new ButtonStyle()
      {
          TextOverride = "text value",
          TextColor = "color",
          BackgroundColor = "color",
          ShowIcon = true,
          TextSize = "12px",
          Enabled = true,
          BorderRadius = "5px",
          TextWeight = "bold|normal|100..900",
      },
      DetailView = new DetailViewStyle()
      {
          Title = new TextViewStyle()
          {
              Visible = true,
              TextColor = "color",
              TextSize = "12px",
              TextWeight = "bold|normal|100..900",
              TextOverride = "text"
          },
          Content = new TextViewStyle() { ... },
          ReceivedTime = new TextViewStyle() { ... },
          Image = new ImageViewStyle()
          {
              Visible = true,
              BackgroundColor = "color"
          },
          Button = new ButtonStyle() { ... }
      },
      ListView = new ListScreenStyle()
      {
          EmptyTitle = new TextViewStyle() { ... },
          EmptyMessage = new TextViewStyle() { ... },
          ErrorTitle = new TextViewStyle() { ... },
          ErrorMessage = new TextViewStyle() { ... },
          Progress = new ProgressBarStyle()
          {
              Visible = true,
              ProgressColor = "color",
              BackgroundColor = "color"
          },
          List = new AppInboxListViewStyle()
          {
              BackgroundColor = "color",
              Item = new AppInboxListItemStyle()
              {
                  BackgroundColor = "color",
                  ReadFlag = new ImageViewStyle() { ... },
                  ReceivedTime = new TextViewStyle() { ... },
                  Title = new TextViewStyle() { ... },
                  Content = new TextViewStyle() { ... },
                  Image = new ImageViewStyle() { ... },
              }
          }
      }
  });
```

Supported color formats:

- Short hex `#rgb` or with alpha `#rgba`
- Hex format `#rrggbb` or `#rrggbbaa`
- RGB format `rgb(255, 255, 255)`
- RGBA format `rgba(255, 255, 255, 1.0)` or `rgba(255 255 255 / 1.0)`
- ARGB format `argb(1.0, 255, 255, 255)`
- Name format `yellow` (names have to be supported by the Android/iOS platform)

Supported size formats:

- Pixels `12px` or `12`
- Scaleable Pixels `12sp`
- Density-independent Pixels `12dp` or `12dip`
- Points `12pt`
- Inches `12in`
- Millimeters `12mm`

> 📘 Note
>
> The iOS platform doesn't support DPI conversions and only accepts number values for size.

Supported text weight formats:

- `normal` - normal/regular style on both platforms.
- `bold` - bold style on both platforms.
- Number from `100` to `900` - mainly usable on iOS. Limited support on Android (100-600 means `normal`; 700-900 means `bold`).

The App Inbox button supports only `bold`. Any other `TextWeight` value shows normal text.

> 📘 Note
>
> You can register your own styling at any time, either before [SDK initialization](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk) or later in some of your screens. Every action in scope of the App Inbox uses the currently registered styles. We recommend registering your styles right before you initialize the SDK.

### App Inbox data API

The SDK provides methods to access App Inbox data directly without accessing the UI layer.

#### Fetch App Inbox

The App Inbox is assigned to an existing customer account, identified by a hard ID. Calling either of the following methods clears the App Inbox:

- `Bloomreach.BloomreachSDK.IdentifyCustomer`
- `Bloomreach.BloomreachSDK.Anonymize`

To prevent large data transfers on each fetch, the SDK stores the App Inbox locally and loads it incrementally. The first fetch transfers the entire App Inbox. Subsequent fetches only transfer new messages.

Fetch the App Inbox assigned to the current customer as follows:

```cs
var res = await Bloomreach.BloomreachSDK.FetchAppInbox();
```

You can also fetch a single message by its ID from the App Inbox as follows:

```cs
var res = await Bloomreach.BloomreachSDK.FetchAppInboxItem(messageId);
```

Fetching a single message triggers fetching the entire App Inbox, including incremental loading. If the App Inbox was fetched previously, the SDK retrieves the data from local storage.

#### Mark message as read

To mark a message as read, call the `MarkAppInboxAsRead` method with the ID of the App Inbox message:

```cs
bool markedAsRead = await Bloomreach.BloomreachSDK.MarkAppInboxAsRead(message.Id);
```

> 🚧 Important
>
> The `MarkAppInboxAsRead` method doesn't trigger a tracking event for opening the message. To track an opened message, call the `Bloomreach.BloomreachSDK.TrackAppInboxOpened` method.

### Track App Inbox events manually

The SDK tracks App Inbox events automatically by default. If you use a [custom implementation](#customize-app-inbox), you're responsible for using the relevant tracking methods in the right places.

#### Track opened App Inbox message

Use the `Bloomreach.BloomreachSDK.TrackAppInboxOpened` method to track the opening of App Inbox messages.

The behavior of `Bloomreach.BloomreachSDK.TrackAppInboxOpened` may be affected by the tracking consent feature, which, when enabled, requires explicit consent for tracking. For details, see [Tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent).

If you want to ignore tracking consent, use `Bloomreach.BloomreachSDK.TrackAppInboxOpenedWithoutTrackingConsent` instead. This method tracks the event regardless of consent.

#### Track clicked App Inbox message action

Use the `Bloomreach.BloomreachSDK.TrackAppInboxClick` method to track action invocations in App Inbox messages.

The behavior of `Bloomreach.BloomreachSDK.TrackAppInboxClick` may be affected by the tracking consent feature, which, when enabled, requires explicit consent for tracking. For details, see [Tracking consent](https://documentation.bloomreach.com/engagement/docs/maui-sdk-tracking-consent).

If you want to ignore tracking consent, use `Bloomreach.BloomreachSDK.TrackAppInboxClickWithoutTrackingConsent` instead. This method tracks the event regardless of consent.
