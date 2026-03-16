using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services;

public class BookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<List<Book>> GetAllAsync()
        => await _bookRepository.GetAllAsync();

    public async Task<Book?> GetByIdAsync(int id)
        => await _bookRepository.GetByIdAsync(id);

    public async Task<List<Book>> SearchAsync(string? title, string? author, string? category)
        => await _bookRepository.SearchAsync(title, author, category);

    public async Task<(bool Success, string Message)> AddBookAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            return (false, "Title cannot be empty.");

        if (string.IsNullOrWhiteSpace(book.Author))
            return (false, "Author cannot be empty.");

        if (book.Quantity < 0)
            return (false, "Quantity must be greater than or equal to 0.");

        var existingBook = await _bookRepository.GetByIsbnAsync(book.ISBN);
        if (existingBook != null)
            return (false, "ISBN must be unique.");

        await _bookRepository.AddAsync(book);
        await _bookRepository.SaveChangesAsync();

        return (true, "Add book successfully.");
    }

    public async Task<(bool Success, string Message)> UpdateBookAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            return (false, "Title cannot be empty.");

        if (string.IsNullOrWhiteSpace(book.Author))
            return (false, "Author cannot be empty.");

        if (book.Quantity < 0)
            return (false, "Quantity must be greater than or equal to 0.");

        var oldBook = await _bookRepository.GetByIdAsync(book.ID);
        if (oldBook == null)
            return (false, "Book not found.");

        var existingIsbn = await _bookRepository.GetByIsbnAsync(book.ISBN);
        if (existingIsbn != null && existingIsbn.ID != book.ID)
            return (false, "ISBN must be unique.");

        oldBook.Title = book.Title;
        oldBook.Author = book.Author;
        oldBook.Category = book.Category;
        oldBook.ISBN = book.ISBN;
        oldBook.Quantity = book.Quantity;

        _bookRepository.Update(oldBook);
        await _bookRepository.SaveChangesAsync();

        return (true, "Update book successfully.");
    }

    public async Task<(bool Success, string Message)> DeleteBookAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book == null)
            return (false, "Book not found.");

        _bookRepository.Delete(book);
        await _bookRepository.SaveChangesAsync();

        return (true, "Delete book successfully.");
    }
}