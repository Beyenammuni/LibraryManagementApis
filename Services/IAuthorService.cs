using LibraryManagementTask.Models;

namespace LibraryManagementTask.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<Author>> GetAllAuthorsAsync();
        Task<Author> GetAuthorByIdAsync(int id);
        Task<Author> CreateAuthorAsync(Author author);
        Task<Author> UpdateAuthorAsync(int id);
        Task<Author> DeleteAuthorAsync(int id);
    }
}
