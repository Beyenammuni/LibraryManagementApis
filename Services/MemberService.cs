using LibraryManagementTask.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Services
{
    public class MemberService : IMembersService
    {
        public readonly AppDbContext _context;

        public MemberService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Member> AddMemberAsync(Member member)
        {
            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member> DeleteMemberAsync(Member member)
        {
            var existingMember = await _context.Members.FindAsync(member.Id);
            if (existingMember == null)
            {
                return null;
            }
            _context.Members.Remove(existingMember);
            await _context.SaveChangesAsync();
            return existingMember;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _context.Members.ToListAsync();
        }

        public async Task<Member> GetMemberByIdAsync(int id)
        {
            var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);
            return member;
        }

        public async Task<Member> UpdateMemberAsync(Member member)
        {
            var existingMember = await _context.Members.FirstOrDefaultAsync(m => m.Id == member.Id);
            
            return existingMember;
        }
    }
}
