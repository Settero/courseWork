using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseWork.Models;

[Index(nameof(DisplayName), IsUnique = true)]
public class User : IdentityUser
{
    public required string DisplayName { get; set; }
}