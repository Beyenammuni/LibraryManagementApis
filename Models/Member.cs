using System.ComponentModel.DataAnnotations;

namespace LibraryManagementTask.Models
{
    public class Member
            {
                public int Id { get; set; }
                [Required, MaxLength(100)]
                public string FullName { get; set; }
                public string Email { get; set; }
                [ MaxLength(20)]
               public string Phone { get; set; }
                public List<BorrowRecord> BorrowRecords { get; set; }   
    }
        }
