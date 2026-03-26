using System.ComponentModel.DataAnnotations;

namespace LibraryManagementTask.Dtos.MembersDtos
{
    public class MembersCreateDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
