namespace LibraryManagementTask.Dtos.BooksDtos
{
    public class BooksCreateDto
    {
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int Quantity { get; set; }
    }
}
