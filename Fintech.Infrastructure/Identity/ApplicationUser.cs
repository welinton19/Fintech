using Microsoft.AspNetCore.Identity;

namespace Fintech.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<long>
{
    public long DomainUserId { get; set; }
    public DateOnly CreatedAt { get; set; }
}
