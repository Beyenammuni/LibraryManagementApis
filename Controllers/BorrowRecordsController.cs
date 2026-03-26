using AutoMapper;
using LibraryManagementTask.Dtos.BorrowRecordsDtos;
using LibraryManagementTask.Dtos.MembersDtos;
using LibraryManagementTask.Models;
using LibraryManagementTask.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.NetworkInformation;

namespace LibraryManagementTask.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    
    public class BorrowRecordController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IBorrowRecordService _borrowRecordService;
        private readonly IMapper _mapper;

        public BorrowRecordController(AppDbContext context, IBorrowRecordService borrowRecordService, IMapper mapper)
        {
            _context = context;
            _borrowRecordService = borrowRecordService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var borrowRecords = await _borrowRecordService.GetAllBorrowRecordsAsync();
            var dto = _mapper.Map<IEnumerable<BorrowRecordDetailsDto>>(borrowRecords);
            return Ok(borrowRecords);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] BorrowRecordDetailsDto borrowRecord)
        {
            var newdto = _mapper.Map<BorrowRecord>(borrowRecord);
            await _borrowRecordService.CreateBorrowRecordAsync(newdto);
            return Ok(newdto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] RecordUpdateDto borrowRecord)
        {
            var existingBorrowRecord = await _borrowRecordService.GetBorrowRecordByIdAsync(id);
            if (existingBorrowRecord == null)
            {
                return NotFound();
            }
            var updatedBorrowRecord = _mapper.Map(borrowRecord, existingBorrowRecord);
            await _borrowRecordService.UpdateBorrowRecordAsync(updatedBorrowRecord);
            return Ok(existingBorrowRecord);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingBorrowRecord = await _borrowRecordService.GetBorrowRecordByIdAsync(id);
            if (existingBorrowRecord == null)
            {
                return NotFound();
            }
            await _borrowRecordService.DeleteBorrowRecordAsync(existingBorrowRecord);
            return Ok(existingBorrowRecord);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var BorrowRecord = await _borrowRecordService.GetBorrowRecordByIdAsync(id);
            if (BorrowRecord == null)
            {
                return NotFound();
            }
            var dto = _mapper.Map<BorrowRecordDetailsDto>(BorrowRecord);
            return Ok(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Borrow(int bookId, int memberId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound("Book not found");

            if (book.Quantity <= 0)
                return BadRequest("No copies available");

            book.Quantity--; 

            var record = new BorrowRecord
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.UtcNow
            };

            _context.BorrowRecords.Add(record);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Book borrowed", available = book.Quantity });
        }

        [HttpPost]
        public async Task<IActionResult> Return(int bookId, int memberId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound("Book not found");

            var record = await _context.BorrowRecords
                .FirstOrDefaultAsync(r => r.BookId == bookId && r.MemberId == memberId && r.ReturnDate == null);

            if (record == null) return NotFound("No active borrow record found");

            record.ReturnDate = DateTime.UtcNow;
            book.Quantity++; 

            await _context.SaveChangesAsync();

            return Ok(new { message = "Book returned", available = book.Quantity });
        }
    }

}

