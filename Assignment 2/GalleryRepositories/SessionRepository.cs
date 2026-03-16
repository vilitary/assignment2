using GalleryBusiness;
using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly LibraryDbContext _context;

    public SessionRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Session session) => await _context.Sessions.AddAsync(session);

    public void Delete(Session session) => _context.Sessions.Remove(session);

    public async Task<Session?> GetBySessionIdAsync(string sessionId)
        => await _context.Sessions.FirstOrDefaultAsync(x => x.SessionID == sessionId);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}