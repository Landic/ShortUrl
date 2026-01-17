namespace ShortUrl.RazorPages.Models
{
    public class AuthResult
    {
        public bool IsSuccess { get; private set; }
        public string? Token { get; private set; }
        public string? Username { get; private set; }
        public string? Role { get; private set; }
        public string? ErrorMessage { get; private set; }

        private AuthResult() { }

        public static AuthResult Success(string token, string username, string role)
        {
            return new AuthResult
            {
                IsSuccess = true,
                Token = token,
                Username = username,
                Role = role
            };
        }

        public static AuthResult Failure(string errorMessage)
        {
            return new AuthResult
            {
                IsSuccess = false,
                ErrorMessage = errorMessage
            };
        }
    }
}
