---
title: Data flushing for MAUI SDK
slug: maui-sdk-data-flushing
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk-setup
content:
  excerpt: Learn how the MAUI SDK uploads data to the Marketing API and how to customize this behavior
---

## Data flushing

The SDK caches data (sessions, events, customer properties, etc.) in an internal database and periodically sends it to the {user.mkg} API. After the data has been uploaded, the values in the {user.mkg} web app are updated, and the cached data is removed from the SDK's internal database. This process is called **data flushing**.

By default, the SDK automatically flushes the data as soon as it is tracked or when the application is backgrounded. You can configure the [flushing mode](#flushing-modes) to customize this behavior to suit your needs.

 You can also turn off automatic flushing completely. In this case, you must [manually flush](#manual-flushing) every time there is data to flush.

The SDK will only flush data when the device has a stable network connection. If a connection error occurs while flushing, it will keep the data cached until the connection is stable and the data is flushed successfully.

## Flushing modes

The SDK supports the following 4 flushing modes (defined in [`BloomreachSDK/Lib/Models/FlushMode.cs`](https://github.com/exponea/bloomreach-maui-sdk/blob/main/BloomreachSDK/Lib/Models/FlushMode.cs)) to specify how often or if data is flushed automatically.

| Name                            | Description |
| ------------------------------- | ----------- |
| `FlushMode.Immediate` (default) | Flushes all data immediately as it is received. |
| `FlushMode.Period`              | Flushes data in the interval specified using `SetFlushPeriod(TimeSpan)` and when the application is closed or goes to the background. |
| `FlushMode.AppClose`            | Flush data any time the application resigns active state. |
| `FlushMode.Manual`              | Disables any automatic upload. It's the responsibility of the developer to [flush data manually](#manual-flushing). |

To set the flushing mode, [initialize the SDK](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#initialize-the-sdk) first, then call the `SetFlushMode()` method with the desired mode as parameter:

```cs
Bloomreach.BloomreachSDK.SetFlushMode(FlushMode.Manual);
```

When using flush mode `FlushMode.Period`, the default interval depends on the platform:

- **Android:** 60 minutes.
- **iOS:** 5 minutes.

To specify a different interval, call the `SetFlushPeriod()` method with a `TimeSpan` value as a parameter. On iOS, `SetFlushPeriod()` also switches the flushing mode to `FlushMode.Period`:

```cs
Bloomreach.BloomreachSDK.SetFlushMode(FlushMode.Period);
Bloomreach.BloomreachSDK.SetFlushPeriod(new TimeSpan(0,10,0)); // 10 minutes
```

To read the current flushing mode and interval, use `GetFlushMode()` and `GetFlushPeriod()`:

```cs
FlushMode mode = Bloomreach.BloomreachSDK.GetFlushMode();
TimeSpan period = Bloomreach.BloomreachSDK.GetFlushPeriod();
```

- **Android:** `GetFlushPeriod()` returns the interval in every flushing mode.
- **iOS:** `GetFlushPeriod()` returns the interval only in `FlushMode.Period`. In other modes, it returns `TimeSpan.Zero`.

## Manual flushing

To manually trigger a data flush to the API, use the following method:

```cs
bool flushed = await Bloomreach.BloomreachSDK.FlushData();
```

The task returns `false` if the upload failed, for example without a network connection.
