using Microsoft.AspNetCore.Identity;

namespace Ivf.Pinfoa.Data.Model
{
    public partial class ApplicationRole : IdentityRole<string>
    {
        public bool Attivo { get; set; }
        public bool IsSelezionabile { get; set; }
        public DateTime DtInsertimento { get; set; }
        public DateTime? DtUltimoAggiornamento { get; set; }
        public string? UtenteUltimoAggironamento { get; set; }

        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; }
        public virtual ICollection<ApplicationRoleClaim> RoleClaims { get; set; }
    }

}
