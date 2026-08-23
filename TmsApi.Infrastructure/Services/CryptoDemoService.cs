namespace TmsApi.Infrastructure.Services;

public class CryptoDemoService
{
    public string HashUserPassword(string plainText)
    {
        // BCrypt automatically generates a unique salt and prepends it to the hash.
        // workFactor: 12 expands key derivations exponentially by 2^12 iterations to slow down brute force
        return BCrypt.Net.BCrypt.HashPassword(plainText, workFactor: 12);
    }

    public bool VerifyUserPassword(string plainText, string hashedDbPassword)
    {
        // Extracts the salt embedded within the hash string automatically to compare values safely
        return BCrypt.Net.BCrypt.Verify(plainText, hashedDbPassword);
    }
}
