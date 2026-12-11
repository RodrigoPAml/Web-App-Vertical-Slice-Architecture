using TasksManager.Shared.Services.Security;

namespace TasksManager.UnitTests.Security
{
    public class HashServiceTests
    {
        private readonly HashService _service = new();

        // bcrypt at this work factor is slow on purpose, so the checks share one hash.
        [Fact]
        public void Hash_IsNotThePlainValue_AndVerifiesOnlyTheSameValue()
        {
            var hash = _service.Hash("correct horse battery");

            Assert.NotEqual("correct horse battery", hash);
            Assert.StartsWith("$2", hash);
            Assert.True(_service.Verify("correct horse battery", hash));
            Assert.False(_service.Verify("wrong password", hash));
            Assert.False(_service.Verify("Correct horse battery", hash));
        }

        [Fact]
        public void Hash_UsesARandomSalt_SoTheSameValueHashesDifferently()
        {
            var first = _service.Hash("same-value-1");
            var second = _service.Hash("same-value-1");

            Assert.NotEqual(first, second);
        }
    }
}
