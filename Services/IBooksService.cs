using LibraryManagementTask.Models;

namespace LibraryManagementTask.Services
{
    public interface IBooksService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
        Task<Book> CreateBookAsync(Book book);
        Task<Book> UpdateBookAsync(Book book);
        Task<Book> DeleteBookAsync(Book book);
        Task<IEnumerable<Book>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Book>> GetByAuthorIdAsync(int authorId);
    }
}
