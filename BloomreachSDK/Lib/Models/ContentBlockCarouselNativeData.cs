namespace Bloomreach;

/// <summary>Event sent by the native carousel; field usage depends on <see cref="MethodName"/>.</summary>
internal class ContentBlockCarouselNativeData
{
    public string MethodName { get; set; } = "";
    public string? PlaceholderId { get; set; }
    public InAppContentBlock? ContentBlock { get; set; }
    public List<InAppContentBlock>? ContentBlocks { get; set; }
    public int? Index { get; set; }
    public int? Count { get; set; }
    public InAppContentBlockAction? Action { get; set; }
    public string? ErrorMessage { get; set; }
    public int? Height { get; set; }
    /// <summary>Set for filterContentBlocks / sortContentBlocks requests; the answer must carry it back.</summary>
    public string? RequestId { get; set; }
}
