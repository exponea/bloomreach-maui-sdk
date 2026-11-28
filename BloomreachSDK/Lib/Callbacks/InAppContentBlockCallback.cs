
namespace Bloomreach
{
    public class InAppContentBlockCallback
    {
        public bool InvokeDefault { get; }
        public InAppContentBlockCallback() : this(true) { }
        public InAppContentBlockCallback(bool invokeDefault) => InvokeDefault = invokeDefault;
        public virtual void OnMessageShown(string placeholderId, InAppContentBlock contentBlock) { }
        public virtual void OnNoMessageFound(string placeholderId) { }
        public virtual void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage) { }
        public virtual void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock) { }
        public virtual void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action) { }
    }
}

