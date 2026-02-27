using OtpNet;
using System.Text;

namespace MySdworx.Web.FunctionalTests.Utilities;

public static class TwoFactorAuthGenerator
{
    /// <summary>
    /// Generates a TOTP (Time-based One-Time Password) code using the provided secret
    /// </summary>
    /// <param name="secret">The base32-encoded secret key</param>
    /// <returns>6-digit TOTP code</returns>
    public static string GenerateTotpCode(string secret)
    {
        if (string.IsNullOrEmpty(secret))
            throw new ArgumentException("Secret cannot be null or empty", nameof(secret));

        try
        {
            var secretBytes = Base32Encoding.ToBytes(secret);
            var totp = new Totp(secretBytes);
            return totp.ComputeTotp();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate TOTP code: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Generates a TOTP code for a specific time (useful for testing)
    /// </summary>
    /// <param name="secret">The base32-encoded secret key</param>
    /// <param name="dateTime">The specific time to generate the code for</param>
    /// <returns>6-digit TOTP code</returns>
    public static string GenerateTotpCode(string secret, DateTime dateTime)
    {
        if (string.IsNullOrEmpty(secret))
            throw new ArgumentException("Secret cannot be null or empty", nameof(secret));

        try
        {
            var secretBytes = Base32Encoding.ToBytes(secret);
            var totp = new Totp(secretBytes);
            return totp.ComputeTotp(dateTime);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to generate TOTP code: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Validates if a TOTP code is correct for the given secret
    /// </summary>
    /// <param name="secret">The base32-encoded secret key</param>
    /// <param name="totpCode">The TOTP code to validate</param>
    /// <param name="windowStep">The tolerance window (default: 1 step = 30 seconds)</param>
    /// <returns>True if the code is valid</returns>
    public static bool ValidateTotpCode(string secret, string totpCode, int windowStep = 1)
    {
        if (string.IsNullOrEmpty(secret))
            throw new ArgumentException("Secret cannot be null or empty", nameof(secret));

        if (string.IsNullOrEmpty(totpCode))
            throw new ArgumentException("TOTP code cannot be null or empty", nameof(totpCode));

        try
        {
            var secretBytes = Base32Encoding.ToBytes(secret);
            var totp = new Totp(secretBytes);
            
            var window = new VerificationWindow(previous: windowStep, future: windowStep);
            return totp.VerifyTotp(totpCode, out _, window);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to validate TOTP code: {ex.Message}", ex);
        }
    }
}