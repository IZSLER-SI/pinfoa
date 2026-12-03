using Microsoft.AspNetCore.Identity;

namespace Ivf.Pinfoa.Data.Model
{
    public class ApplicationUserToken : IdentityUserToken<string>
    {
        public virtual ApplicationUser User { get; set; }
    }

}
