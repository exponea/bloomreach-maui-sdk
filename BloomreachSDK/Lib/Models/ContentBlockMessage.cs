
public class ContentBlockMessage
{
    public string id;
    public string name;
    public DateFilter dateFilter;
    public Frequency frequency;
    public int loadPriority;
    public string contentType;
    public string html;
    public string trackingConsentCategory;
    public string[] placeholders;
    public int[] tags;
    public InAppContentBlocksDisplayStatus displayState;
    public PersonalizedInAppContentBlockResponse personalized;

    public ContentBlockMessage(
        string id,
        string name,
        DateFilter dateFilter,
        Frequency frequency,
        int loadPriority,
        string contentType,
        string html,
        string trackingConsentCategory,
        string[] placeholders,
        int[] tags,
        InAppContentBlocksDisplayStatus displayState,
        PersonalizedInAppContentBlockResponse personalized
    ) {
        this.id = id;
        this.name = name;
        this.dateFilter = dateFilter;
        this.frequency = frequency;
        this.loadPriority = loadPriority;
        this.contentType = contentType;
        this.html = html;
        this.trackingConsentCategory = trackingConsentCategory;
        this.placeholders = placeholders;
        this.tags = tags;
        this.displayState = displayState;
        this.personalized = personalized;
    }
}

public enum Frequency
{
    always, oncePerVisit, onlyOnce, untilVisitorInteracts
}

public class DateFilter
{

    public bool enabled;
    public int fromDate;
    public int toDate;

    public DateFilter(
        bool enabled,
        int fromDate,
        int toDate
    )
    {
        this.enabled = enabled;
        this.fromDate = fromDate;
        this.toDate = toDate;
    }
}

public class InAppContentBlocksDisplayStatus
{

    public DateTime? displayed;
    public DateTime? interacted;

    public InAppContentBlocksDisplayStatus(
        DateTime? displayed,
        DateTime? interacted
    )
    {
        this.displayed = displayed;
        this.interacted = interacted;
    }
}

public class PersonalizedInAppContentBlockResponse
{

    public string id;
    public InAppContentBlocksStatus status;
    public int ttlSeconds;
    public int variantId;
    public bool hasTrackingConsent;
    public string variantName;
    public InAppContentBlockContentType contentType;
    public string html;
    public DateTime ttlSeen;

    public PersonalizedInAppContentBlockResponse(
        string id,
        InAppContentBlocksStatus status,
        int ttlSeconds,
        int variantId,
        bool hasTrackingConsent,
        string variantName,
        InAppContentBlockContentType contentType,
        string html,
        DateTime ttlSeen
    ) {
        this.id = id;
        this.status = status;
        this.ttlSeconds = ttlSeconds;
        this.variantId = variantId;
        this.hasTrackingConsent = hasTrackingConsent;
        this.variantName = variantName;
        this.contentType = contentType;
        this.html = html;
        this.ttlSeen = ttlSeen;
    }
}

public enum InAppContentBlocksStatus
{
    ok,
    filterNotMatched,
    doesNotExist
}

public enum InAppContentBlockContentType
{
    html,
    native
}