using Bloomreach.Utils;

namespace Bloomreach
{
    /// <summary>
    /// Runtime control of in-app content blocks: warm content ahead of showing a placeholder, wait for it,
    /// or evict it after a known content change. Rendering and tracking stay with
    /// <see cref="View.InAppContentBlockPlaceholder"/> and <see cref="View.InAppContentBlockCarousel"/>.
    /// Access it through <see cref="BloomreachSDK.InAppContentBlocks"/>. Requires a configured SDK.
    /// </summary>
    public sealed class InAppContentBlocksController
    {
        internal InAppContentBlocksController() { }

        /// <summary>
        /// Starts loading content for the placeholder IDs and returns their availability.
        /// Without a deadline, waits until each ID is Ready or Empty. With a deadline, returns a snapshot when it expires:
        /// unresolved IDs are reported as Loading on iOS and Empty on Android, and loading continues in the background.
        /// </summary>
        /// <returns>Availability per placeholder ID; empty if the SDK is not configured.</returns>
        public Task<Dictionary<string, InAppContentBlockAvailability>> Prefetch(IEnumerable<string> placeholderIds, TimeSpan? deadline = null)
        {
            var request = new Dictionary<string, object> { { "ids", placeholderIds.ToList() } };
            if (deadline.HasValue)
            {
                request["deadlineMs"] = (long)deadline.Value.TotalMilliseconds;
            }
            return BloomreachSDK.InvokeFetchMethod(
                "InAppContentBlocksPrefetch",
                ConverterUtils.SerializeInput(request),
                new Dictionary<string, InAppContentBlockAvailability>()
            );
        }

        /// <summary>
        /// Waits up to <paramref name="deadline"/> for a placeholder's content to become Ready or Empty, starting the load if needed.
        /// </summary>
        /// <returns>The decision; TimedOut also if the SDK is not configured.</returns>
        public Task<InAppContentBlockAvailabilityDecision> Availability(string placeholderId, TimeSpan deadline)
        {
            var request = new Dictionary<string, object>
            {
                { "id", placeholderId },
                { "deadlineMs", (long)deadline.TotalMilliseconds },
            };
            return BloomreachSDK.InvokeFetchMethod(
                "InAppContentBlocksAvailability",
                ConverterUtils.SerializeInput(request),
                new InAppContentBlockAvailabilityDecision()
            );
        }

        /// <summary>
        /// Evicts loaded content for the placeholder IDs after a known content change. Do not call it to acknowledge
        /// a successful prefetch: that discards the warmed content.
        /// </summary>
        /// <param name="reason">Diagnostic label written to verbose logs.</param>
        public void Invalidate(IEnumerable<string> placeholderIds, string reason, InAppContentBlockInvalidateMode mode = InAppContentBlockInvalidateMode.Eager)
        {
            var request = new Dictionary<string, object>
            {
                { "ids", placeholderIds.ToList() },
                { "reason", reason },
                { "mode", mode },
            };
            BloomreachSDK.Instance.Channel.InvokeMethod("InAppContentBlocksInvalidate", ConverterUtils.SerializeInput(request));
        }
    }
}
