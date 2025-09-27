using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public interface ILoanService
    {
        Task<IEnumerable<Loan>> GetAllAsync();
        Task<bool> CheckoutAsync(int bookId, int memberId, int days);
        Task<bool> ReturnAsync(int loanId);
    }
}
