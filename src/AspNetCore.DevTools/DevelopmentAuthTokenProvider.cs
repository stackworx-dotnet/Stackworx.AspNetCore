namespace Stackworx.AspNetCore.DevTools;

using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Generates a cryptographically secure random token on startup and validates
/// incoming tokens using constant-time comparison to prevent timing attacks.
/// </summary>
public sealed class DevelopmentAuthTokenProvider
{
    private readonly byte[] expectedTokenBytes;

    /// <summary>
    /// Initializes a new instance of <see cref="DevelopmentAuthTokenProvider"/>,
    /// generating a fresh random token.
    /// </summary>
    public DevelopmentAuthTokenProvider()
    {
        this.Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        this.expectedTokenBytes = Encoding.UTF8.GetBytes(this.Token);
    }

    /// <summary>Gets the generated development auth token.</summary>
    public string Token { get; }

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="incomingToken"/> matches
    /// the generated token using constant-time comparison.
    /// </summary>
    public bool IsValid(string? incomingToken)
    {
        if (string.IsNullOrWhiteSpace(incomingToken))
        {
            return false;
        }

        var incomingTokenBytes = Encoding.UTF8.GetBytes(incomingToken);
        return incomingTokenBytes.Length == this.expectedTokenBytes.Length
               && CryptographicOperations.FixedTimeEquals(this.expectedTokenBytes, incomingTokenBytes);
    }
}
