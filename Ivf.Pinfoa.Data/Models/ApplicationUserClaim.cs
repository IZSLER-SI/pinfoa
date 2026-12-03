using Microsoft.AspNetCore.Identity;

namespace Ivf.Pinfoa.Data.Model
{
    public class ApplicationUserClaim : IdentityUserClaim<string>
    {
        public virtual ApplicationUser User { get; set; }
    }

}
