using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;

    public AuthService(IUserRepository userRepository, ISessionRepository sessionRepository)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<(bool Success, string Message, User? User, Session? Session)> LoginAsync(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            return (false, "Email does not exist.", null, null);

        if (!BCrypt.Net.BCrypt.Verify(password, user.Password))
            return (false, "Invalid password.", null, null);

        var session = new Session
        {
            SessionID = Guid.NewGuid().ToString(),
            UserID = user.ID,
            Role = user.Role,
            ExpiresAt = DateTime.Now.AddHours(2)
        };

        await _sessionRepository.AddAsync(session);
        await _sessionRepository.SaveChangesAsync();

        return (true, "Login successful.", user, session);
    }

    public async Task LogoutAsync(Session session)
    {
        _sessionRepository.Delete(session);
        await _sessionRepository.SaveChangesAsync();
    }
}