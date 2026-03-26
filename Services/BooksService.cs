using LibraryManagementTask.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LibraryManagementTask.Services
{
    public class BooksService : IBooksService
    {
        private readonly AppDbContext _context;
        public BooksService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Book> CreateBookAsync(Book book)
        {
           await _context.Books.AddAsync(book);
           await _context.SaveChangesAsync();
            return book;

        }

        public async Task<Book> DeleteBookAsync(Book book)
        {
            var existingBook = await _context.Books.SingleOrDefaultAsync(b => b.Id == book.Id);
            if (existingBook == null)
                return null;
            _context.Books.Remove(existingBook);
            await _context.SaveChangesAsync();
            return existingBook;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            var books = await _context.Books.Include(b => b.Author).Include(b => b.Category).ToListAsync();
            return books;
        }

        public async Task<IEnumerable<Book>> GetByAuthorIdAsync(int authorId)
        {
            var books = await _context.Books.Where(b => b.AuthorId == authorId)
                .OrderByDescending(b => b.Price)
                .Include(b => b.Author).Include(b => b.Category).ToListAsync();
            return books;
        }

        public async Task<IEnumerable<Book>> GetByCategoryIdAsync(int categoryId)
        {
           var books = await _context.Books.Where(b => b.CategoryId == categoryId)
                .OrderByDescending(b=>b.Price)
                .Include(b=>b.Author).Include(b=>b.Category).ToListAsync();
            return books;
        }

        public async Task<Book> GetBookByIdAsync(int id)
        {
            var book = await _context.Books.SingleOrDefaultAsync(b => b.Id == id);
            return book;
        }

        public async Task<Book> UpdateBookAsync(Book book)
        {
            var existingBook = _context.Books.SingleOrDefault(b => b.Id == book.Id);
            if (existingBook == null)
                return null;
             _context.Update(existingBook);
            await _context.SaveChangesAsync();
            return existingBook;
        }
    }
}
