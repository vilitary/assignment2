using GalleryBusiness.Models;

namespace GalleryRepositories.Interfaces;

public interface ISessionRepository
{
    Task AddAsync(Session session);
    Task<Session?> GetBySessionIdAsync(string sessionId);
    void Delete(Session session);
    Task SaveChangesAsync();
}