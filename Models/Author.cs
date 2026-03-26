using System.ComponentModel.DataAnnotations;

namespace LibraryManagementTask.Models
{
   public class Author
            {
                public int Id { get; set; }
               [Required, MaxLength(100)]
               public string FullName { get; set; }
                public string Country { get; set; }
                public List<Book> Books { get; set; } 
            }
        }
