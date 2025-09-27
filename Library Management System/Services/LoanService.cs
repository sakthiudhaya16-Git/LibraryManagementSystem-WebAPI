using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public class LoanService : ILoanService
    {
        private readonly AppDbContext _context;
        public LoanService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Loan>> GetAllAsync() =>
            await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsNoTracking()
                .ToListAsync();

        public async Task<bool> CheckoutAsync(int bookId, int memberId, int days)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.AvailableCopies <= 0) return false;

            var member = await _context.Members.FindAsync(memberId);
            if (member == null) return false;

            book.AvailableCopies -= 1;

            var loan = new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowedAt = DateTime.UtcNow,
                DueAt = DateTime.UtcNow.AddDays(days)
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReturnAsync(int loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null || loan.ReturnedAt.HasValue) return false;

            loan.ReturnedAt = DateTime.UtcNow;
            loan.Book.AvailableCopies += 1;

            return await _context.SaveChangesAsync() > 0;
        }
    }
}
