using CleanArchitecture.Domain.Abstractions;

namespace CleanArchitecture.Domain.Users.UserErrors
{
    public static class UserErrors
    {
        public static Error UserNotFound => new(
            "User.NotFound",
            "The user does not exist.");

        public static Error InvalidCredentials => new(
            "User.InvalidCredentials",
            "The provided credentials are invalid.");
    }
}
