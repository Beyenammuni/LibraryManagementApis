using LibraryManagementTask.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Services
{
    public class BorrowRecordService : IBorrowRecordService
    {
        private readonly AppDbContext _context;
        public async Task<BorrowRecord> CreateBorrowRecordAsync(BorrowRecord borrowRecord)
        {
            await _context.BorrowRecords.AddAsync(borrowRecord);
            await _context.SaveChangesAsync();
             return borrowRecord;
        }

        public async Task<BorrowRecord> DeleteBorrowRecordAsync(BorrowRecord borrowRecord)
        {
            var existingRecord = await _context.BorrowRecords.FindAsync(borrowRecord.Id);
            _context.Remove(existingRecord);
            await _context.SaveChangesAsync();
                return existingRecord;
        }

        public async Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync()
        {
            return await _context.BorrowRecords.ToListAsync();
        }

        public async Task<BorrowRecord> GetBorrowRecordByIdAsync(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);
            return record;
        }

        public async Task<BorrowRecord> UpdateBorrowRecordAsync(BorrowRecord borrowRecord)
        {
            var existingRecord = await _context.BorrowRecords.FindAsync(borrowRecord.Id);
            _context.BorrowRecords.Update(existingRecord);
            await _context.SaveChangesAsync();
            return existingRecord;
        }
    }
}
