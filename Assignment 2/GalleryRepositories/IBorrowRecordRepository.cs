using GalleryBusiness.Models;

namespace GalleryRepositories.Interfaces;

public interface IBorrowRecordRepository
{
    Task AddAsync(BorrowRecord record);
    Task<List<BorrowRecord>> GetAllAsync();
    Task<List<BorrowRecord>> GetByUserIdAsync(int userId);
    Task<BorrowRecord?> GetActiveBorrowAsync(int userId, int bookId);
    Task<int> CountActiveBorrowsByBookIdAsync(int bookId);
    Task SaveChangesAsync();
}