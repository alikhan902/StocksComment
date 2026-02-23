using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class AppUser : IdentityUser
    {
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;
        public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
    }
}
