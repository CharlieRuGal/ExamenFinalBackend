using HackerRank1.DTO;

namespace HackerRank1.Services;

public interface IAuthenticationService
{
    Task<User?> AuthenticateAsync(string email, string password);
}

public class AuthenticationService : IAuthenticationService
{
    public Task<User?> AuthenticateAsync(string email, string password)
    {
        if (email == "admin" && password == "1234")
        {
            User user = new User()
            {
                Id = 1,
                Email = email,
                Password = password,
                Role = "admin"
            };

            return Task.FromResult<User?>(user);
        }

        return Task.FromResult<User?>(null);
    }
}