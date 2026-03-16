using GalleryBusiness.Models;

namespace GalleryRepositories.Interfaces;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetByIsbnAsync(string isbn);
    Task<List<Book>> SearchAsync(string? title, string? author, string? category);
    Task AddAsync(Book book);
    void Update(Book book);
    void Delete(Book book);
    Task SaveChangesAsync();
}