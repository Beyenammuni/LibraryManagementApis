using LibraryManagementTask.Data.AuthersDtos;
using LibraryManagementTask.Data.CategoriesDtos;
using LibraryManagementTask.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var authors = await _context.Authors.ToListAsync();
            return Ok(authors);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] AuthorsCreateDto authers)
        {
            var newAuthor = new Author
            {
                FullName = authers.FullName,
                Country = authers.Country
            };
            _context.Authors.Add(newAuthor);
            await _context.SaveChangesAsync();
            return Ok(newAuthor);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] AuthorsDetailsDto Author)
        {
            var existingAuthor = await _context.Authors.FirstOrDefaultAsync(c => c.Id == id);
            if (existingAuthor == null)
            {
                return NotFound();
            }
            existingAuthor.Id = Author.Id;
            existingAuthor.FullName = Author.FullName;
            existingAuthor.Country = Author.Country;
            await _context.SaveChangesAsync();
            return Ok(existingAuthor);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingAuthor = await _context.Authors.FirstOrDefaultAsync(c => c.Id == id);
            if (existingAuthor == null)
            {
                return NotFound();
            }
            _context.Authors.Remove(existingAuthor);
            await _context.SaveChangesAsync();
            return Ok(existingAuthor);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var Author = await _context.Authors.FirstOrDefaultAsync(c => c.Id == id);
            if (Author == null)
            {
                return NotFound();
            }
            return Ok(Author);
        }
    }
}
