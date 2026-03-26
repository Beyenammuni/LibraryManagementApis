using AutoMapper;
using LibraryManagementTask.Dtos.BooksDtos;
using LibraryManagementTask.Models;
using LibraryManagementTask.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IBooksService _booksService;
        private readonly IMapper _mapper;
        public BooksController(AppDbContext context, IBooksService booksService, IMapper mapper = null)
        {
            _booksService = booksService;
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var existingBooks = await _booksService.GetAllBooksAsync();
            var dto = _mapper.Map<IEnumerable<BooksDetailsDto>>(existingBooks);
            return Ok(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm]BooksCreateDto book)
        {
            var addBook = _mapper.Map<Book>(book);
            await _booksService.CreateBookAsync(addBook);
            return Ok(addBook);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm]BooksDetailsDto book)
        {
            var existingBook = await _booksService.GetBookByIdAsync(id);
            if (existingBook == null)
                return NotFound();
           var updatedBook = _mapper.Map(book, existingBook);
            await _booksService.UpdateBookAsync(updatedBook);
            return Ok(existingBook);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingBook = await _booksService.GetBookByIdAsync(id);
            if (existingBook == null)
                return NotFound();
            await _booksService.DeleteBookAsync(existingBook);
            return Ok(existingBook);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var existingBook = await _booksService.GetBookByIdAsync(id);
            if (existingBook == null)
                return NotFound();
            var dto = _mapper.Map<BooksDetailsDto>(existingBook);
            return Ok(dto);
        }
        [HttpGet("GetByCategoryId")]
        public async Task<IActionResult> GetByCategoryId(int categoryId)
        {
            var existingBook = await _booksService.GetByCategoryIdAsync(categoryId);
                if (existingBook == null)
                return NotFound();
                var autoDto = _mapper.Map<IEnumerable<BooksDetailsDto>>(existingBook);
            return Ok(autoDto);
        }
        [HttpGet("GetByAuthorId")]
        public async Task<IActionResult> GetByAuthorId(int authorId)
        {
            var existingBook = await _booksService.GetByAuthorIdAsync(authorId);
            if (existingBook == null)
                return NotFound();
               var autoDto = _mapper.Map<IEnumerable<BooksDetailsDto>>(existingBook);
            return Ok(autoDto);
        }
    }
}
