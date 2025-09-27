using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required] public string ISBN { get; set; }
        [Required] public string Title { get; set; }
        public string Author { get; set; }

        public int TotalCopies { get; set; } = 1;
        public int AvailableCopies { get; set; } = 1;

        public ICollection<Loan> Loans { get; set; }
    }
}
