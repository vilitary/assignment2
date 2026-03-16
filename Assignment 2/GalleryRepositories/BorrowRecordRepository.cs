using GalleryBusiness;
using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories;

public class BorrowRecordRepository : IBorrowRecordRepository
{
    private readonly LibraryDbContext _context;

    public BorrowRecordRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(BorrowRecord record) => await _context.BorrowRecords.AddAsync(record);

    public async Task<int> CountActiveBorrowsByBookIdAsync(int bookId)
    {
        return await _context.BorrowRecords.CountAsync(x => x.BookID == bookId && !x.Returned);
    }

    public async Task<BorrowRecord?> GetActiveBorrowAsync(int userId, int bookId)
    {
        return await _context.BorrowRecords
            .FirstOrDefaultAsync(x => x.UserID == userId && x.BookID == bookId && !x.Returned);
    }

    public async Task<List<BorrowRecord>> GetAllAsync()
    {
        return await _context.BorrowRecords
            .Include(x => x.User)
            .Include(x => x.Book)
            .ToListAsync();
    }

    public async Task<List<BorrowRecord>> GetByUserIdAsync(int userId)
    {
        return await _context.BorrowRecords
            .Include(x => x.Book)
            .Where(x => x.UserID == userId)
            .ToListAsync();
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}