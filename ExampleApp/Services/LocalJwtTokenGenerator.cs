using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace ExampleApp.Services;

/// <summary>
/// !!! WARNING for developers.
/// Proof of concept for the example app only. In production, SDK auth tokens (JWT) MUST be generated
/// by a secure backend. Never ship a signing secret inside an application.
/// </summary>
public static class LocalJwtTokenGenerator
{
    private const int ExpirationMinutes = 15;
    private static string _secret = "";
    private static string _keyId = "";

    public static void Configure(string secret, string keyId)
    {
        _secret = secret;
        _keyId = keyId;
        MemoryLogger.Info($"JWT generator configured, kid: {keyId}");
    }

    public static bool IsConfigured => _secret.Length > 0 && _keyId.Length > 0;

    public static string? GenerateToken(IDictionary<string, string> customerIds)
    {
        if (!IsConfigured)
        {
            MemoryLogger.Warn("JWT generator is not configured, skipping token generation");
            return null;
        }
        if (customerIds.Count == 0)
        {
            MemoryLogger.Warn("A token without customer IDs would not be valid, skipping generation");
            return null;
        }
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(ExpirationMinutes);
        var header = Base64Url(JsonConvert.SerializeObject(new { typ = "JWT", alg = "HS512", kid = _keyId }));
        var payload = Base64Url(JsonConvert.SerializeObject(new { exp = expiresAt.ToUnixTimeSeconds(), ids = customerIds }));
        var signingInput = $"{header}.{payload}";
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_secret));
        var signature = Base64Url(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)));
        MemoryLogger.Info($"JWT generated, expires at {expiresAt:O}, ids: {string.Join(", ", customerIds.Keys)}");
        return $"{signingInput}.{signature}";
    }

    private static string Base64Url(string value) => Base64Url(Encoding.UTF8.GetBytes(value));

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
