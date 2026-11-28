namespace Bloomreach
{
    /// <summary>
    /// Receives events of an <see cref="View.InAppContentBlockCarousel"/>. Override the methods you need.
    /// Methods may be called on a background thread.
    /// </summary>
    public class ContentBlockCarouselCallback
    {
        /// <param name="overrideDefaultBehavior">
        /// If true, the SDK does not handle actions itself (opening links, closing); handle them in <see cref="OnActionClicked"/>.
        /// </param>
        /// <param name="trackActions">If false, the SDK does not track clicks and closes automatically.</param>
        public ContentBlockCarouselCallback(bool overrideDefaultBehavior = false, bool trackActions = true)
        {
            OverrideDefaultBehavior = overrideDefaultBehavior;
            TrackActions = trackActions;
        }

        public bool OverrideDefaultBehavior { get; }
        public bool TrackActions { get; }

        /// <summary>A content block was shown; <paramref name="index"/> is its position among <paramref name="count"/> blocks.</summary>
        public virtual void OnMessageShown(string placeholderId, InAppContentBlock contentBlock, int index, int count) { }
        /// <summary>The set of content blocks rotated by the carousel changed.</summary>
        public virtual void OnMessagesChanged(int count, IList<InAppContentBlock> contentBlocks) { }
        public virtual void OnNoMessageFound(string placeholderId) { }
        public virtual void OnError(string placeholderId, InAppContentBlock? contentBlock, string errorMessage) { }
        public virtual void OnCloseClicked(string placeholderId, InAppContentBlock contentBlock) { }
        public virtual void OnActionClicked(string placeholderId, InAppContentBlock contentBlock, InAppContentBlockAction action) { }
        /// <summary>The carousel content height changed, in device-independent units. The view resizes itself.</summary>
        public virtual void OnHeightUpdate(string placeholderId, int height) { }

        /// <summary>
        /// Chooses which content blocks the carousel shows. Return a subset of <paramref name="source"/>;
        /// content blocks not in <paramref name="source"/> are ignored. Called synchronously on a background
        /// thread and must return quickly. By default all content blocks are shown.
        /// </summary>
        public virtual IList<InAppContentBlock> FilterContentBlocks(IList<InAppContentBlock> source) => source;

        /// <summary>
        /// Orders the content blocks of the carousel. <paramref name="source"/> is already in the default order
        /// (by priority, then name). Called synchronously and must return quickly.
        /// </summary>
        public virtual IList<InAppContentBlock> SortContentBlocks(IList<InAppContentBlock> source) => source;

        internal bool HasCustomFilter => IsOverridden(nameof(FilterContentBlocks));
        internal bool HasCustomSort => IsOverridden(nameof(SortContentBlocks));

        private bool IsOverridden(string methodName) =>
            GetType().GetMethod(methodName, new[] { typeof(IList<InAppContentBlock>) })?.DeclaringType != typeof(ContentBlockCarouselCallback);
    }
}
