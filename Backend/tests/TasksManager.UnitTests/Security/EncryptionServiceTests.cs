using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using TasksManager.Shared.Services.Security;

namespace TasksManager.UnitTests.Security
{
    public class EncryptionServiceTests
    {
        private static EncryptionService CreateService(byte[] key = null)
        {
            key ??= Enumerable.Range(1, 32).Select(i => (byte)i).ToArray();
            return new EncryptionService(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string> { ["Encryption:Key"] = Convert.ToBase64String(key) })
                .Build());
        }

        [Theory]
        [InlineData("hello")]
        [InlineData("accents: ação, café, 日本語")]
        [InlineData("a much longer value that spans more than one AES block, with symbols !@#$%^&*()")]
        public void Decrypt_ReturnsWhatWasEncrypted(string plain)
        {
            var service = CreateService();

            Assert.Equal(plain, service.Decrypt(service.Encrypt(plain)));
        }

        [Fact]
        public void Encrypt_HidesThePlainText()
        {
            var cipher = CreateService().Encrypt("super secret");

            Assert.DoesNotContain("super secret", cipher);
        }

        [Fact]
        public void Encrypt_UsesARandomIv_SoTheSameValueEncryptsDifferently()
        {
            var service = CreateService();

            Assert.NotEqual(service.Encrypt("same value"), service.Encrypt("same value"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void EmptyValues_PassThrough(string value)
        {
            var service = CreateService();

            Assert.Equal(value, service.Encrypt(value));
            Assert.Equal(value, service.Decrypt(value));
        }

        [Fact]
        public void Decrypt_WithAnotherKey_Fails()
        {
            var cipher = CreateService().Encrypt("secret");
            var otherKey = Enumerable.Range(100, 32).Select(i => (byte)i).ToArray();

            Assert.ThrowsAny<CryptographicException>(() => CreateService(otherKey).Decrypt(cipher));
        }
    }
}
