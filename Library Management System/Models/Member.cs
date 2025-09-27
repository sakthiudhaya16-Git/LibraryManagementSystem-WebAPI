using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required] public string FullName { get; set; }
        [EmailAddress] public string Email { get; set; }

        public DateTime JoinedOn { get; set; } = DateTime.UtcNow;

        public ICollection<Loan> Loans { get; set; }
    }
}
