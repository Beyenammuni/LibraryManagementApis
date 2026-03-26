using LibraryManagementTask.Models;

namespace LibraryManagementTask.Services
{
    public interface IBorrowRecordService
    {
            Task<BorrowRecord> CreateBorrowRecordAsync(BorrowRecord borrowRecord);
            Task<BorrowRecord> GetBorrowRecordByIdAsync(int id);
            Task<IEnumerable<BorrowRecord>> GetAllBorrowRecordsAsync();
            Task<BorrowRecord> UpdateBorrowRecordAsync(BorrowRecord borrowRecord);
            Task<BorrowRecord> DeleteBorrowRecordAsync(BorrowRecord borrowRecord);
    }
}
