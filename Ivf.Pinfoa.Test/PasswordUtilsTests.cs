using Ivf.Pinfoa.Web.Utility;
using Xunit;

namespace Ivf.Pinfoa.Test;

public class PasswordUtilsTests
{
    [Fact]
    public void GeneraPasswordCasuale_RispettaLeRegoleDiIdentity()
    {
        for (var i = 0; i < 200; i++)
        {
            var password = PasswordUtils.GeneraPasswordCasuale();
            Assert.Equal(32, password.Length);
            Assert.Contains(password, char.IsUpper);
            Assert.Contains(password, char.IsLower);
            Assert.Contains(password, char.IsDigit);
            Assert.Contains(password, c => !char.IsLetterOrDigit(c));
        }
    }

    [Fact]
    public void GeneraPasswordCasuale_NonRipetePassword()
    {
        var password = Enumerable.Range(0, 1000).Select(_ => PasswordUtils.GeneraPasswordCasuale()).ToHashSet();
        Assert.Equal(1000, password.Count);
    }

    [Fact]
    public void GeneraPasswordCasuale_NonDipendeDalCodiceFiscale()
    {
        Assert.DoesNotContain("sp!D", PasswordUtils.GeneraPasswordCasuale());
    }
}
