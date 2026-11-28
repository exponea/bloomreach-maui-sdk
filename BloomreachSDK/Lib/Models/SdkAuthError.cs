using System.Runtime.Serialization;

namespace Bloomreach
{
    /// <summary>Why the SDK needs a new SDK auth token.</summary>
    public enum SdkAuthErrorCode
    {
        [EnumMember(Value = "TOKEN_ABOUT_TO_EXPIRE")]
        TokenAboutToExpire,
        [EnumMember(Value = "TOKEN_EXPIRED")]
        TokenExpired,
        [EnumMember(Value = "TOKEN_REJECTED")]
        TokenRejected,
        [EnumMember(Value = "TOKEN_NOT_PROVIDED")]
        TokenNotProvided,
        /// <summary>iOS only; reserved by the native SDK and not currently reported.</summary>
        [EnumMember(Value = "TOKEN_INSUFFICIENT")]
        TokenInsufficient,
    }

    /// <summary>Delivered to the callback set with <see cref="BloomreachSDK.SetSdkAuthErrorCallback"/>.</summary>
    public class SdkAuthError
    {
        public SdkAuthErrorCode ErrorCode { get; set; }

        /// <summary>Customer IDs at the time of the error, to request a token for the same customer. May be empty.</summary>
        public Dictionary<string, string> CustomerIds { get; set; } = new();
    }
}
