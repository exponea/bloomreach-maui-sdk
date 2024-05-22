using Bloomreach;

namespace Bloomreach;

/**
Wraps all possible data for In app content block communication
*/
internal struct InAppContentBlockNativeData {
    public string MethodName;
    public string PlaceholderId;
    public InAppContentBlock? ContentBlock;
    public InAppContentBlockAction? Action;
    public string? ErrorMessage;
    public string? HeightUpdate;
    public bool? ContentReadyUpdate;
}
