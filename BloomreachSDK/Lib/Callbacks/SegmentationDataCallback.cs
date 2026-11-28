namespace Bloomreach
{
    /// <summary>
    /// Receives segmentation data for one exposing category whenever it changes.
    /// Register it with <see cref="BloomreachSDK.RegisterSegmentationDataCallback"/>.
    /// Either pass <c>onNewData</c> or override <see cref="OnNewData"/>.
    /// </summary>
    public class SegmentationDataCallback
    {
        private readonly Action<IList<Segment>>? _onNewData;

        /// <param name="exposingCategory">Segmentation category to observe, for example <c>discovery</c>, <c>merchandising</c> or <c>content</c>.</param>
        /// <param name="includeFirstLoad">If true, the callback also receives the data loaded when it is registered.</param>
        /// <param name="onNewData">Called with the current segments of the category.</param>
        public SegmentationDataCallback(string exposingCategory, bool includeFirstLoad = false, Action<IList<Segment>>? onNewData = null)
        {
            ExposingCategory = exposingCategory;
            IncludeFirstLoad = includeFirstLoad;
            _onNewData = onNewData;
        }

        public string ExposingCategory { get; }
        public bool IncludeFirstLoad { get; }

        /// <summary>Identifies this registration on the native side.</summary>
        internal string CallbackId { get; } = Guid.NewGuid().ToString("N");

        public virtual void OnNewData(IList<Segment> segments) => _onNewData?.Invoke(segments);
    }
}
