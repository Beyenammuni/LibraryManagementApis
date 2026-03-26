using System.ComponentModel.DataAnnotations;

namespace LibraryManagementTask.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int Quantity { get; set; }

        public Category Category { get; set; } 
        public Author Author { get; set; }     
        public List<BorrowRecord> BorrowRecords { get; set; }
    }
}
