---
title: Fetch data for MAUI SDK
slug: maui-sdk-fetch-data
category:
  uri: /branches/2/categories/guides/Developers
parent:
  uri: maui-sdk
content:
  excerpt: Fetch personalized recommendations, consent categories, and real-time customer segments with the Bloomreach MAUI SDK, and observe segment changes in your app.
---

## Fetch recommendations

Use the `FetchRecommendation` method to get personalized recommendations for the current customer from an {user.mkg} [recommendation model](https://documentation.bloomreach.com/engagement/docs/recommendations).

The method returns a list of `CustomerRecommendation` objects containing the recommendation engine data and recommended item IDs.

### Arguments

| Name      | Type                                                            | Description |
| --------- | --------------------------------------------------------------- | ----------- |
| `options` | [CustomerRecommendationOptions](#customerrecommendationoptions) | Recommendation options. |

### CustomerRecommendationOptions

| Name                         | Type                          | Description |
| ---------------------------- | ----------------------------- | ----------- |
| `Id` (required)              | `string`                      | ID of your recommendation model. |
| `FillWithRandom`             | `bool?`                       | If `true`, fills the recommendations with random items until the size is reached. Applies when models can't recommend enough items. |
| `Size`                       | `int`                         | Upper limit for the number of recommendations to return. Defaults to 10. |
| `Items`                      | `Dictionary<string, string>?` | If present, the recommendations are related not only to a customer, but to products with IDs specified in this array. Item IDs from the catalog used to train the recommendation model must be used. Input product IDs in a dictionary as `[product_id: weight]`, where the value weight determines the preference strength for the given product (bigger number = higher preference).<br/><br/>Example:<br/>`["product_id_1": "1", "product_id_2": "2",]` |
| `NoTrack`                    | `bool?`                       | Default value: `false`. |
| `CatalogAttributesWhitelist` | `List<string>?`               | Returns only the specified attributes from catalog items. If empty or not set, returns all attributes.<br/><br/>Example:<br/>`["item_id", "title", "link", "image_link"]` |

### Example

```cs
var recommendations = await Bloomreach.BloomreachSDK.FetchRecommendation(
    new CustomerRecommendationOptions(
        id: recommendationId.Text,
        fillWithRandom: true)
);
```

### Result object

#### CustomerRecommendation

| Name                      | Type                         | Description |
| ------------------------- | ---------------------------- | ----------- |
| `EngineName`              | `string`                     | Name of the recommendation engine used. |
| `ItemId`                  | `string`                     | ID of the recommended item. |
| `RecommendationId`        | `string`                     | ID of the recommendation engine (model) used. |
| `RecommendationVariantId` | `string?`                    | ID of the recommendation engine variant used. |
| `Data`                    | `Dictionary<string, object>` | The recommendation engine data and recommended item IDs returned from the server. |

## Fetch consent categories

Use the `FetchConsents` method to get a list of your consent categories and their definitions.

Use it to get your existing consent categories and their properties, such as sources and translations. This is useful when you render a consent form.

The method returns a list of `Consent` objects.

### Example

```cs
var consents = await Bloomreach.BloomreachSDK.FetchConsents();
```

### Result object

#### Consent

| Name                 | Type                                             | Description |
| -------------------- | ------------------------------------------------ | ----------- |
| `Id`                 | `string`                                         | Name of the consent category. |
| `LegitimateInterest` | `bool`                                           | If the user has legitimate interest. |
| `Sources`            | [ConsentSources](#consentsources)                | The sources of this consent. |
| `Translations`       | `Dictionary<string, Dictionary<string, string>>` | Contains the translations for the consent.<br/><br/>Keys of this dictionary are the short ISO language codes (for example `en`, `cz`, `sk`...) and the values are dictionaries containing the translation key as the dictionary key and translation value as the dictionary value. |

#### ConsentSources

| Name                  | Type   | Description |
| --------------------- | ------ | ----------- |
| `CreatedFromCrm`      | `bool` | Manually created from the web app. |
| `Imported`            | `bool` | Imported from the importing wizard. |
| `FromConsentPage`     | `bool` | Tracked from the consent page. |
| `PrivateApi`          | `bool` | API which uses basic authentication. |
| `PublicApi`           | `bool` | API which only uses public token for authentication. |
| `TrackedFromScenario` | `bool` | Tracked from the scenario from event node. |

## Fetch customer segments

Use real-time segments to personalize your app's content. The SDK returns the segments that the current customer belongs to in an exposing category configured in {user.mkg}, for example `discovery`, `merchandising`, or `content`.

### Get segments once

```csharp
List<Segment> segments = await Bloomreach.BloomreachSDK.GetSegments("discovery");
foreach (var segment in segments)
{
    Console.WriteLine($"{segment.Id} in segmentation {segment.SegmentationId}");
}
```

Pass `force: true` to always fetch from the platform instead of using the SDK's cache. Without `force: true`, the SDK fetches the segments only in these cases:

- The cache is empty.
- The cache belongs to a previous customer.
- The cache is older than 5 seconds.

The task returns an empty list if the SDK isn't configured.

### Observe segment changes

Register a `SegmentationDataCallback` to be notified whenever the customer's segments in a category change. A change can happen, for example, after `IdentifyCustomer` or after you track an event that moves the customer into another segment:

```csharp
var callback = new SegmentationDataCallback(
    exposingCategory: "discovery",
    includeFirstLoad: true, // also deliver the segments loaded at registration
    onNewData: segments => UpdateRecommendations(segments)
);
Bloomreach.BloomreachSDK.RegisterSegmentationDataCallback(callback);

// When you no longer need updates:
Bloomreach.BloomreachSDK.UnregisterSegmentationDataCallback(callback);
```

You can register several callbacks, including several for the same category. The SDK may call the callback on a background thread. Before you update the UI, switch to the main thread, for example with `MainThread.BeginInvokeOnMainThread`. `StopIntegration` removes all callbacks.

The SDK reloads the segments in the following cases:

- You register a callback while the SDK is configured.
- You configure the SDK while a callback registered with `includeFirstLoad: true` exists.
- An event is tracked, including the customer properties that `IdentifyCustomer` tracks.
  - **Android:** after the event has been uploaded.
  - **iOS:** only in `FlushMode.Immediate`.

The SDK waits 5 seconds after a trigger before it reloads, so events tracked in quick succession lead to one request. After a reload, the SDK notifies the callbacks whose category changed. A callback registered with `includeFirstLoad: true` also receives the result of its first reload when nothing changed.

> 🚧 Use immediate flushing
>
> Segments are calculated from the events uploaded to {user.mkg}. To get accurate results, keep the [flushing mode](https://documentation.bloomreach.com/engagement/docs/maui-sdk-data-flushing#flushing-modes) `FlushMode.Immediate` (the default).

### Segment

| Name             | Type      | Description |
| ---------------- | --------- | ----------- |
| `Id`             | `string?` | ID of the segment. |
| `SegmentationId` | `string?` | ID of the segmentation the segment belongs to. |

`Segment` is a `Dictionary<string, string>`, so any additional values returned by the platform are available by key.

### Troubleshooting

The SDK logs the segmentation process with the prefix `Segments:`. For example, it logs when it skips a reload because no callback is registered or when a fetch fails. To see all of these messages, set the [log level](https://documentation.bloomreach.com/engagement/docs/maui-sdk-setup#log-level) to `Verbose`. Supporting processes, such as HTTP communication, log without this prefix.
