
namespace Bloomreach
{
    public class InAppContentBlockCallback
    {
        /// <param name="overrideDefaultBehavior">
        /// If true, the SDK does not handle content block events itself (tracking them and opening action links);
        /// handle them in the methods below and track them with the <c>TrackInAppContentBlock*</c> methods if you need them.
        /// </param>
        public InAppContentBlockCallback(bool overrideDefaultBehavior = false) => OverrideDefaultBehavior = overrideDefaultBehavior;

        public bool OverrideDefaultBehavior { get; }

        public virtual void OnMessageShown(string placeholderId, InAppContentBlock contentBlock) { }
        public virtual void OnNoMessageFound(string placeholderId) { }
        public virtual void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage) { }
        public virtual void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock) { }
        public virtual void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action) { }
    }
}

