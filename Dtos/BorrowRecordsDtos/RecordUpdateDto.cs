namespace LibraryManagementTask.Dtos.BorrowRecordsDtos
{
    public class RecordUpdateDto
    {
        
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
    }
}
