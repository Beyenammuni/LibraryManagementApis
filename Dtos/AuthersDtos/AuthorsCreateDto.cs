using System.ComponentModel.DataAnnotations;

namespace LibraryManagementTask.Data.AuthersDtos
{
    public class AuthorsCreateDto
    {
        public string FullName { get; set; }
        public string Country { get; set; }
    }
}
