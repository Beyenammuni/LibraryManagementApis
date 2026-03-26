namespace LibraryManagementTask.Services
{
    public interface IMembersService
    {

        Task<IEnumerable<Models.Member>> GetAllMembersAsync();
        Task<Models.Member> GetMemberByIdAsync(int id);
        Task<Models.Member> AddMemberAsync(Models.Member member);
        Task<Models.Member> UpdateMemberAsync(Models.Member member);
        Task<Models.Member> DeleteMemberAsync(Models.Member member);
    }
}
