using LibraryManagementTask.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Services
{
    public class AuthorsService : IAuthorService
    {
            private readonly AppDbContext _context;
        public AuthorsService(AppDbContext context)
            {
            _context = context;
             }

        public async Task<Author> CreateAuthorAsync(Author author)
        {
           await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
            return author;

        }

        public async Task<Author> DeleteAuthorAsync(int id)
        {
            var deletedAuthor = await _context.Authors.SingleOrDefaultAsync(a => a.Id == id);
            return deletedAuthor;
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            return await _context.Authors.ToListAsync();
        }

        public Task<Author> GetAuthorByIdAsync(int id)
        {
           var author =  _context.Authors.SingleOrDefaultAsync(a => a.Id == id);
            return author;
        }

        public async Task<Author> UpdateAuthorAsync(int id)
        {
            var autherToUpdate = await _context.Authors.SingleOrDefaultAsync(a => a.Id == id);
            _context.Authors.Update(autherToUpdate);
            await _context.SaveChangesAsync();
            return autherToUpdate;
        }
    }
}
