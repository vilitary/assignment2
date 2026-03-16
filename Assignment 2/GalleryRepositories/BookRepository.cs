using GalleryBusiness;
using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllAsync()
        => await _context.Books.ToListAsync();

    public async Task<Book?> GetByIdAsync(int id)
        => await _context.Books.FirstOrDefaultAsync(x => x.ID == id);

    public async Task<Book?> GetByIsbnAsync(string isbn)
        => await _context.Books.FirstOrDefaultAsync(x => x.ISBN == isbn);

    public async Task<List<Book>> SearchAsync(string? title, string? author, string? category)
    {
        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(x => x.Title.Contains(title));

        if (!string.IsNullOrWhiteSpace(author))
            query = query.Where(x => x.Author.Contains(author));

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.Category.Contains(category));

        return await query.ToListAsync();
    }

    public async Task AddAsync(Book book)
        => await _context.Books.AddAsync(book);

    public void Update(Book book)
        => _context.Books.Update(book);

    public void Delete(Book book)
        => _context.Books.Remove(book);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}