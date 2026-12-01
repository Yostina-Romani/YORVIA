using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using YORVIA.Application.Abstractions.Authentication;
using YORVIA.Application.Features.Authentication.DTOs;
using YORVIA.Infrastructure.Persistence;
using YORVIA.YORVIA.Domain.Entities;

namespace YORVIA.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {

        private readonly UserManager<ApplicationUser> _usermanager;
        private readonly YORVIADbContext _context;
        public IdentityService(UserManager<ApplicationUser> userManager,YORVIADbContext yORVIADbContext)
        {
            _usermanager = userManager;
            _context = yORVIADbContext;
        }
        public async Task<IdentityRegistrationResult> RegisterUserAsync(
    string username, string password, string email,
    string brandName, string brandSlug)
        {
            var slug = brandSlug.Trim().ToLower();

            if (await _context.brands.AnyAsync(b => b.Slug == slug))
            {
                return new IdentityRegistrationResult
                {
                    succeeded = false,
                    Errors = new Dictionary<string, string[]>
                    {
                        ["brandSlug"] = new[] { "This site address is already taken." }
                    }
                };
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var brand = new Brand
            {
                Id = Guid.NewGuid(),
                Name = brandName.Trim(),
                Slug = slug
            };
            _context.brands.Add(brand);
            await _context.SaveChangesAsync();

            var user = new ApplicationUser
            {
                name = username,
                Email = email,
                UserName = email,
                BrandId = brand.Id
            };

            var createResult = await _usermanager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return new IdentityRegistrationResult
                {
                    succeeded = false,
                    Errors = MapIdentityErrors(createResult.Errors)
                };
            }

            var roleResult = await _usermanager.AddToRoleAsync(user, "User");
            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return new IdentityRegistrationResult
                {
                    succeeded = false,
                    Errors = new Dictionary<string, string[]>
                    {
                        ["general"] = new[] { "We couldn't complete registration. Please try again." }
                    }
                };
            }

            await transaction.CommitAsync();
            return new IdentityRegistrationResult { succeeded = true };
        }

        private static Dictionary<string, string[]> MapIdentityErrors(IEnumerable<IdentityError> identityErrors)
        {
            var errors = new Dictionary<string, List<string>>();
            foreach (var error in identityErrors)
            {
                string field;
                string message;

                switch (error.Code)
                {
                    case "DuplicateEmail":
                        field = "email";
                        message = "This email is already registered.";
                        break;
                    case "DuplicateUserName":
                        field = "username";
                        message = "This username is already taken.";
                        break;
                    case "InvalidEmail":
                        field = "email";
                        message = "please enter a valid email address";
                        break;

                    case "PasswordTooShort":
                    case "PasswordRequiresDigit":
                    case "PasswordRequiresLower":
                    case "PasswordRequiresUpper":
                    case "PasswordRequiresNonAlphanumeric":
                    case "PasswordRequiresUniqueChars":
                        field = "password";
                        message =
                            "Password does not meet the required security rules.";
                        break;

                    default:
                        field = "general";
                        message = "Some registration information is invalid.";
                        break;

                }
                if (!errors.ContainsKey(field))
                {
                    errors[field] = new List<string>();

                }
                if (!errors[field].Contains(message))
                {
                    errors[field].Add(message);
                }

            }

            return errors.ToDictionary(item => item.Key,
                item => item.Value.ToArray());
        }




        public async Task<IdentityLoginResult?> LoginUserAsync(string password, string email)
        {
            var user = await _usermanager.FindByEmailAsync(email);
            if (user == null) return null;

            if (await _usermanager.IsLockedOutAsync(user)) return null;

            if (!await _usermanager.CheckPasswordAsync(user, password))
            {
                await _usermanager.AccessFailedAsync(user);
                return null;
            }

            await _usermanager.ResetAccessFailedCountAsync(user);

            var roles = await _usermanager.GetRolesAsync(user);
            return new IdentityLoginResult
            {
                Email = user.Email!,
                UserId = user.Id,
                Roles = roles,
                BrandId = user.BrandId
            };
        }
    }
}
