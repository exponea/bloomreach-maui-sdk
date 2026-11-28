namespace Bloomreach
{
    /// <summary>
    /// A customer segment returned by the segmentation API. Values are kept as received from the platform;
    /// <see cref="Id"/> and <see cref="SegmentationId"/> are the keys always present.
    /// </summary>
    public class Segment : Dictionary<string, string>
    {
        public Segment() { }
        public Segment(IDictionary<string, string> source) : base(source) { }

        /// <summary>The segment ID.</summary>
        public string? Id => TryGetValue("id", out var value) ? value : null;

        /// <summary>The ID of the segmentation the segment belongs to.</summary>
        public string? SegmentationId => TryGetValue("segmentation_id", out var value) ? value : null;
    }
}
