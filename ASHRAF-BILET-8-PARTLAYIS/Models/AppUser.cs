using Microsoft.AspNetCore.Identity;

namespace ASHRAF_BILET_8_PARTLAYIS.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
