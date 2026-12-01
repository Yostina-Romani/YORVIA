using System.ComponentModel.DataAnnotations;

namespace YORVIA.Application.Features.Authentication.DTOs
{
    public class RegisterRequestDTO
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;

        [RegularExpression(@"^[a-z0-9]+(-[a-z0-9]+)*$",
    ErrorMessage = "Use lowercase English letters, numbers and dashes only.")]
        public string BrandSlug { get; set; } = string.Empty;
    }
}
