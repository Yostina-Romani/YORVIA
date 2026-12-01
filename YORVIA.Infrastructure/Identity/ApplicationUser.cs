using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.Infrastructure.Identity
{
    public class ApplicationUser:IdentityUser
    {
        [Required]
        public string name { get; set; } = string.Empty;

        public Guid ?BrandId { get; set; }
        public Brand ?Brand { get; set; }
    }
}
