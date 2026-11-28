package com.bloomreach.sdk.maui.android.util

import com.bloomreach.sdk.maui.android.exception.BloomreachDataException
import com.exponea.sdk.models.DateFilter
import com.exponea.sdk.models.InAppContentBlock
import com.exponea.sdk.models.InAppContentBlockAction
import com.exponea.sdk.models.InAppContentBlockActionType
import com.exponea.sdk.models.InAppContentBlockFrequency
import com.exponea.sdk.models.InAppContentBlockPersonalizedData
import com.exponea.sdk.models.InAppContentBlockStatus
import com.exponea.sdk.models.InAppContentBlockType

val InAppContentBlockParser: InAppContentBlock? = null
internal fun InAppContentBlock?.parseFrom(source: Map<String, Any?>): InAppContentBlock {
    val personalized = source.getRequired<Boolean>("isContentPersonalized")
    val contentType = InAppContentBlockTypeParser.fromMauiValue(source.getNullSafely("contentType"))
    val content = source.getNullSafelyMap<Any>("content")
    val dateFilterMap =
        source.getNullSafelyMap<Any>("dateFilter")
            ?: throw BloomreachDataException.missingProperty("contentBlock")
    val target = InAppContentBlock(
        id = source.getRequired("id"),
        name = source.getRequired("name"),
        dateFilter = DateFilterParser.parseFrom(dateFilterMap),
        rawFrequency = InAppContentBlockFrequencyParser.fromMauiValue(
            source.getNullSafely("frequency")
        ).name.lowercase(),
        priority = source.getNullSafely("priority"),
        consentCategoryTracking = source.getNullSafely("consentCategoryTracking"),
        // personalized blocks carry their content in personalizedData instead
        content = if (personalized) null else content,
        placeholders = source.getNullSafelyArray("placeholders") ?: listOf(),
        rawContentType = if (personalized) null else contentType.name.lowercase()
    )
    if (personalized) {
        target.setPersonalizedData(
            InAppContentBlockPersonalizedData(
                blockId = source.getRequired("id"),
                rawStatus = InAppContentBlockStatusParser.fromMauiValue(
                    source.getRequired("status")
                ).name,
                timeToLive = source.getNullSafely("ttlSeconds"),
                rawHasTrackingConsent = source.getNullSafely("hasTrackingConsent") ?: true,
                variantId = source.getNullSafely("variantId"),
                variantName = source.getNullSafely("variantName"),
                rawContentType = contentType.name.lowercase(),
                content = content
            )
        )
    }
    return target
}
internal fun InAppContentBlock.toMap(): Map<String, Any> {
    val target = mutableMapOf<String, Any>()
    target["id"] = id
    target["name"] = name
    dateFilter?.toMap()?.let { target["dateFilter"] = it }
    rawFrequency?.let { target["frequency"] = it.lowercase() }
    priority?.let { target["priority"] = it }
    consentCategoryTracking?.let { target["consentCategoryTracking"] = it }
    content?.let { target["content"] = it }
    target["placeholders"] = placeholders
    rawContentType?.let { target["contentType"] = it.lowercase() }
    target["isContentPersonalized"] = isContentPersonalized()
    if (isContentPersonalized() && getPersonalizedData() != null) {
        target["status"] = status.toMauiValue()
        getPersonalizedData()?.timeToLive?.let { target["ttlSeconds"] = it }
        target["hasTrackingConsent"] = hasTrackingConsent
        getPersonalizedData()?.variantId?.let { target["variantId"] = it }
        getPersonalizedData()?.variantName?.let { target["variantName"] = it }
        contentType.toMauiValue()?.let { target["contentType"] = it }
        getPersonalizedData()?.content?.let { target["content"] = it }
    }
    return target
}

val InAppContentBlockActionParser: InAppContentBlockAction? = null
internal fun InAppContentBlockAction?.parseFrom(
    source: Map<String, Any?>
): InAppContentBlockAction = InAppContentBlockAction(
    type = InAppContentBlockActionTypeParser.fromMauiValue(source.getRequired("type")),
    url = source.getNullSafely("url"),
    name = source.getNullSafely("name")
)

private fun InAppContentBlockActionType?.fromMauiValue(
    source: String
): InAppContentBlockActionType = when (source.lowercase()) {
    "deeplink" -> InAppContentBlockActionType.DEEPLINK
    "browser" -> InAppContentBlockActionType.BROWSER
    else -> InAppContentBlockActionType.CLOSE
}

val InAppContentBlockActionTypeParser: InAppContentBlockActionType? = null
internal fun InAppContentBlockAction.toMap(): Map<String, Any> {
    val target = mutableMapOf<String, Any>()
    target["type"] = type.toMauiValue()
    url?.let { target["url"] = it }
    name?.let { target["name"] = it }
    return target
}

private fun InAppContentBlockActionType.toMauiValue(): String = when (this) {
    InAppContentBlockActionType.DEEPLINK -> "Deeplink"
    InAppContentBlockActionType.BROWSER -> "Browser"
    else -> "Close"
}

private fun DateFilter.toMap(): Map<String, Any> {
    val target = mutableMapOf<String, Any>()
    target["enabled"] = enabled
    fromDate?.let { target["fromDate"] = it }
    toDate?.let { target["toDate"] = it }
    return target
}

private fun InAppContentBlockType.toMauiValue(): String? {
    when (this) {
        InAppContentBlockType.HTML -> return "Html"
        InAppContentBlockType.NATIVE -> return "Native"
        else -> return null
    }
}

private fun InAppContentBlockStatus.toMauiValue(): String {
    when (this) {
        InAppContentBlockStatus.OK -> return "Ok"
        InAppContentBlockStatus.NOT_MATCHED -> return "FilterNotMatched"
        InAppContentBlockStatus.NOT_EXIST -> return "DoesNotExist"
        else -> return "FilterNotMatched"
    }
}

/**
 * Field `personalizedData` are invisible for wrapper, wait for nativeSDK update and remove this method
 */
internal fun InAppContentBlock.setPersonalizedData(
    personalizedData: InAppContentBlockPersonalizedData
) {
    InAppContentBlock::class.java.getDeclaredField("personalizedData").let {
        it.isAccessible = true
        it.set(this, personalizedData)
    }
}

/**
 * Field `personalizedData` are invisible for wrapper, wait for nativeSDK update and remove this method
 */
internal fun InAppContentBlock.getPersonalizedData(): InAppContentBlockPersonalizedData? {
    return InAppContentBlock::class.java.getDeclaredField("personalizedData").let {
        it.isAccessible = true
        return@let it.get(this) as? InAppContentBlockPersonalizedData
    }
}
val DateFilterParser: DateFilter? = null
internal fun DateFilter?.parseFrom(source: Map<String, Any?>): DateFilter = DateFilter(
    enabled = source.getRequired("enabled"),
    fromDate = source.getNullSafely<Double>("fromDate")?.toInt(),
    toDate = source.getNullSafely<Double>("toDate")?.toInt()
)
val InAppContentBlockFrequencyParser: InAppContentBlockFrequency? = null
internal fun InAppContentBlockFrequency?.fromMauiValue(
    source: String?
): InAppContentBlockFrequency = when (source?.lowercase()) {
    "always" -> InAppContentBlockFrequency.ALWAYS
    "oncepervisit" -> InAppContentBlockFrequency.ONCE_PER_VISIT
    "onlyonce" -> InAppContentBlockFrequency.ONLY_ONCE
    "untilvisitorinteracts" -> InAppContentBlockFrequency.UNTIL_VISITOR_INTERACTS
    else -> InAppContentBlockFrequency.UNKNOWN
}
val InAppContentBlockTypeParser: InAppContentBlockType? = null
internal fun InAppContentBlockType?.fromMauiValue(source: String?): InAppContentBlockType =
    when (source?.lowercase()) {
        "html" -> InAppContentBlockType.HTML
        "native" -> InAppContentBlockType.NATIVE
        else -> InAppContentBlockType.NOT_DEFINED
    }
val InAppContentBlockStatusParser: InAppContentBlockStatus? = null
internal fun InAppContentBlockStatus?.fromMauiValue(source: String?): InAppContentBlockStatus =
    when (source?.lowercase()) {
        "ok" -> InAppContentBlockStatus.OK
        "filternotmatched" -> InAppContentBlockStatus.NOT_MATCHED
        "doesnotexist" -> InAppContentBlockStatus.NOT_EXIST
        else -> InAppContentBlockStatus.UNKNOWN
    }
