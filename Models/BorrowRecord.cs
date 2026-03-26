namespace LibraryManagementTask.Models
{
    public class BorrowRecord
            {
                public int Id { get; set; }
                public int BookId { get; set; }
                public int MemberId { get; set; }
                public DateTime BorrowDate { get; set; }
                public DateTime? ReturnDate { get; set; }
                public string Status { get; set; }
                public Book Book { get; set; }    
                public Member Member { get; set; }
          }
}
