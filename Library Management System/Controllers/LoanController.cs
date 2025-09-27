using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _service;
        public LoansController(ILoanService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(int bookId, int memberId, int days = 14)
        {
            var result = await _service.CheckoutAsync(bookId, memberId, days);
            return result ? Ok("Checkout successful") : BadRequest("Checkout failed");
        }

        [HttpPost("return/{loanId}")]
        public async Task<IActionResult> Return(int loanId)
        {
            var result = await _service.ReturnAsync(loanId);
            return result ? Ok("Book returned") : BadRequest("Return failed");
        }
    }
}
