namespace Bloomreach
{
    /// <summary>
    /// Receives in-app message events, see <see cref="BloomreachSDK.SetInAppMessageCallback"/>.
    /// Override the methods you need. Methods may be called on a background thread.
    /// </summary>
    public class InAppMessageCallback
    {
        /// <param name="overrideDefaultBehavior">
        /// If true, the SDK does not handle button actions itself (opening links); handle them in <see cref="InAppMessageClickAction"/>.
        /// </param>
        /// <param name="trackActions">
        /// If false, the SDK does not track clicks and closes; use <see cref="BloomreachSDK.TrackInAppMessageClick"/>
        /// and <see cref="BloomreachSDK.TrackInAppMessageClose"/> if you need them.
        /// </param>
        public InAppMessageCallback(bool overrideDefaultBehavior = false, bool trackActions = true)
        {
            OverrideDefaultBehavior = overrideDefaultBehavior;
            TrackActions = trackActions;
        }

        public bool OverrideDefaultBehavior { get; }
        public bool TrackActions { get; }

        /// <summary>The message was shown to the user.</summary>
        public virtual void InAppMessageShown(InAppMessage message) { }
        /// <summary>The user clicked an action button.</summary>
        public virtual void InAppMessageClickAction(InAppMessage message, InAppMessageButton button) { }
        /// <summary>The message was closed; <paramref name="interaction"/> is false when it closed by itself (timeout).</summary>
        public virtual void InAppMessageCloseAction(InAppMessage message, InAppMessageButton? button, bool interaction) { }
        /// <summary>Showing the message failed. <paramref name="message"/> is null when the failure isn't tied to one message.</summary>
        public virtual void InAppMessageError(InAppMessage? message, string errorMessage) { }
    }
}
