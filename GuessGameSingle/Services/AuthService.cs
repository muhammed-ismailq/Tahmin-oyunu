using GuessGameSingle.Helpers;
using GuessGameSingle.Models;
using GuessGameSingle.Repositories;

namespace GuessGameSingle.Services;

public class AuthService
{
    private readonly SqlUserRepository _userRepository;

    public AuthService(SqlUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public User? Login(string username, string password)
    {
        var user = _userRepository.GetByUsername(username);
        if (user is null) return null;
        return user.PasswordHash == password ?
            user : null;
    }
}

