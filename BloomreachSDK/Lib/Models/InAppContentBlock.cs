namespace Bloomreach
{
    public struct InAppContentBlock
    {
        public string Id;
        public string Name;
        public InAppContentBlockDateFilter DateFilter;
        public InAppContentBlockFrequency? Frequency;
        public int? Priority;
        public string? ConsentCategoryTracking;
        public IDictionary<string, object>? Content;
        public List<string> Placeholders;
        public InAppContentBlockStatus Status;
        public int? TtlSeconds;
        public bool HasTrackingConsent;
        public int? VariantId;
        public string? VariantName;
        public InAppContentBlockContentType? ContentType;
        public bool IsContentPersonalized;
    }
}

