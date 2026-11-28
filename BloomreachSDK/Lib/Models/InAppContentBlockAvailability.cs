using System.Runtime.Serialization;

namespace Bloomreach
{
    /// <summary>Runtime availability of an in-app content block placeholder.</summary>
    public enum InAppContentBlockAvailability
    {
        [EnumMember(Value = "ready")]
        Ready,
        [EnumMember(Value = "loading")]
        Loading,
        [EnumMember(Value = "empty")]
        Empty,
    }

    /// <summary>How invalidated content is refreshed.</summary>
    public enum InAppContentBlockInvalidateMode
    {
        /// <summary>Evict cached content and immediately start loading it again.</summary>
        [EnumMember(Value = "eager")]
        Eager,
        /// <summary>Evict cached content and load it on next access.</summary>
        [EnumMember(Value = "lazy")]
        Lazy,
    }

    public enum InAppContentBlockAvailabilityStatus
    {
        [EnumMember(Value = "resolved")]
        Resolved,
        [EnumMember(Value = "timedOut")]
        TimedOut,
    }

    /// <summary>
    /// Result of <see cref="InAppContentBlocksController.Availability"/>. <c>TimedOut</c> means only that the wait ended;
    /// loading continues in the background.
    /// </summary>
    public class InAppContentBlockAvailabilityDecision
    {
        public InAppContentBlockAvailabilityStatus Status { get; set; } = InAppContentBlockAvailabilityStatus.TimedOut;

        /// <summary>Ready or Empty when <see cref="Status"/> is Resolved; otherwise null.</summary>
        public InAppContentBlockAvailability? Availability { get; set; }
    }
}
