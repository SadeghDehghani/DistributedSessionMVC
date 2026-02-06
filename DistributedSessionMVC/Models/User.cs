using Microsoft.AspNetCore.Identity;

namespace DistributedSessionMVC.Models
{
    public class User: IdentityUser
    {
        public string? FullName { get; set; }
    }
}
