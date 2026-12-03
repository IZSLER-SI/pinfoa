using Microsoft.AspNetCore.Identity;

namespace Ivf.Pinfoa.Data.Model
{
    public class ApplicationUserLogin : IdentityUserLogin<string>
    {
        public virtual ApplicationUser User { get; set; }
    }

}
