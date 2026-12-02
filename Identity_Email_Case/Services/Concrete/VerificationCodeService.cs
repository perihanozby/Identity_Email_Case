
using Identity_Email_Case.Options;
using Identity_Email_Case.Services.Abstract;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Identity_Email_Case.Services.Concrete
{
    public class VerificationCodeService
        : IVerificationCodeService
    {
        private readonly byte[] _secretKey;

        public VerificationCodeService(
            IOptions<VerificationCodeSettings> options)
        {
            _secretKey = Convert.FromBase64String(
                options.Value.SecretKey);

            if (_secretKey.Length < 32)
            {
                throw new InvalidOperationException(
                    "Verification secret key must be at least 32 bytes.");
            }
        }

        public string GenerateCode()
        {
            return RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();
        }

        public string HashCode(
            string userId, string code)
        {
            var message = $"{userId}:{code}";

            var messageBytes =
                Encoding.UTF8.GetBytes(message);

            var hashBytes = HMACSHA256.HashData(
                _secretKey,
                messageBytes);

            return Convert.ToHexString(hashBytes);
        }

        public bool VerifyHash(
            string userId,
            string code,
            string storedHash)
        {
            var generatedHash = HashCode(userId, code);

            var generatedBytes =
                Convert.FromHexString(generatedHash);

            var storedBytes =
                Convert.FromHexString(storedHash);

            return CryptographicOperations.FixedTimeEquals(
                generatedBytes,
                storedBytes);
        }
    }
}
