using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class BorrowService
{
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowRecordRepository _borrowRecordRepository;

    public BorrowService(IBookRepository bookRepository, IBorrowRecordRepository borrowRecordRepository)
    {
        _bookRepository = bookRepository;
        _borrowRecordRepository = borrowRecordRepository;
    }

    public async Task<(bool Success, string Message)> BorrowBookAsync(int userId, int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            return (false, "Book not found.");

        var activeBorrowCount = await _borrowRecordRepository.CountActiveBorrowsByBookIdAsync(bookId);

        if (book.Quantity <= activeBorrowCount)
            return (false, "This book is out of stock.");

        var existingBorrow = await _borrowRecordRepository.GetActiveBorrowAsync(userId, bookId);
        if (existingBorrow != null)
            return (false, "You have already borrowed this book and not returned it yet.");

        var record = new BorrowRecord
        {
            UserID = userId,
            BookID = bookId,
            BorrowDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            Returned = false
        };

        await _borrowRecordRepository.AddAsync(record);
        await _borrowRecordRepository.SaveChangesAsync();

        return (true, "Borrow book successfully.");
    }

    public async Task<List<BorrowRecord>> GetAllRecordsAsync()
        => await _borrowRecordRepository.GetAllAsync();

    public async Task<List<BorrowRecord>> GetRecordsByUserAsync(int userId)
        => await _borrowRecordRepository.GetByUserIdAsync(userId);
}