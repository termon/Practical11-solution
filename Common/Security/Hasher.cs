using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Common.Security;

public static class Hasher 
{
    private const int SaltLength = 16;       // 128-bit salt
    private const int HashLength = 32;       // 256-bit derived key
    private const int IterationCount = 100_000;

    public static bool IsHashed(string base64)
    {
        if (base64.Contains(':'))
        {
            base64 = base64.Trim();
            var parts = base64.Split(':');
            var isSaltBase64  = (parts[0].Length % 4 == 0) && Regex.IsMatch(parts[0], @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
            var isHashBaseH64 = (parts[1].Length % 4 == 0) && Regex.IsMatch(parts[1], @"^[a-zA-Z0-9\+/]*={0,3}$", RegexOptions.None);
            return isSaltBase64 && isHashBaseH64;
        }
        return false;           
    }
    public static string Hash(string input)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);

        // check that input is not already hashed
        if (IsHashed(input)) return input;

        var salt = GenerateSalt(SaltLength);
        var hash = KeyDerivation.Pbkdf2(
            password: input,
            salt: salt,
            prf: KeyDerivationPrf.HMACSHA512,
            iterationCount: IterationCount,
            numBytesRequested: HashLength);

        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string hash, string input)
    {
        if (string.IsNullOrWhiteSpace(hash) || string.IsNullOrEmpty(input))
        {
            return false;
        }
        
        // check that hash is in expected format
        try
        {
            var parts = hash.Split(':', StringSplitOptions.None);

            if (parts.Length != 2)
                return false;

            var salt = Convert.FromBase64String(parts[0]);
            var expectedHash = Convert.FromBase64String(parts[1]);

            if (salt.Length != SaltLength)
                return false;

            if (expectedHash.Length != HashLength)
                return false;

            var actualHash = KeyDerivation.Pbkdf2(
                password: input,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA512,
                iterationCount: IterationCount,
                numBytesRequested: HashLength);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }

    // Private Methods
    private static byte[] GenerateSalt(int length)
    {
        return RandomNumberGenerator.GetBytes(length);
    }
}
