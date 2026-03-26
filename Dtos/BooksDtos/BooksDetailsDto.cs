using System.ComponentModel.DataAnnotations;

namespace LibraryManagementTask.Dtos.BooksDtos
{
    public class BooksDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int Quantity { get; set; }
    }
}
