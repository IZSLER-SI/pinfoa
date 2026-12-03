using Ivf.Pinfoa.Data.Model;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ivf.Pinfoa.Test
{
    public class FakePasswordHasher : IPasswordHasher<ApplicationUser>
    {
        public string HashPassword(ApplicationUser user, string password)
        {
            return "hashed_password";
        }

        public PasswordVerificationResult VerifyHashedPassword(ApplicationUser user, string hashedPassword, string providedPassword)
        {
            return hashedPassword == "hashed_password" ? PasswordVerificationResult.Success : PasswordVerificationResult.Failed;
        }
    }
}
