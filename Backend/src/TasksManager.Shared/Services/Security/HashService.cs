namespace TasksManager.Shared.Services.Security
{
    public class HashService
    {
        private const int WorkFactor = 13;

        public string Hash(string value) => BCrypt.Net.BCrypt.HashPassword(value, WorkFactor);

        public bool Verify(string value, string hash) => BCrypt.Net.BCrypt.Verify(value, hash);
    }
}
