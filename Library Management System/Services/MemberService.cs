using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly AppDbContext _context;
        public MemberService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Member>> GetAllAsync() =>
            await _context.Members.AsNoTracking().ToListAsync();

        public async Task<Member> GetByIdAsync(int id) =>
            await _context.Members.FindAsync(id);

        public async Task<Member> CreateAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }
    }
}
