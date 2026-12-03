using Microsoft.AspNetCore.Identity;

namespace Ivf.Pinfoa.Data.Model
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public partial class ApplicationUser : IdentityUser
    {
        public string CodiceFiscale { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string? Email { get; set; }
        public string? Pec { get; set; }
        public DateTime DataNascita { get; set; }
        public string LuogoNascita { get; set; }
        public string? TipoRecapitoTelefonico { get; set; }
        public string? NumeroRecapitoTelefonico { get; set; }
        public string? Cittadinanza { get; set; }
        public string? Nazionalita { get; set; }
        public int CodiceStatoIscrizione { get; set; }
        public DateTime DtAccettazionePrivacy { get; set; }
        public bool Attivo { get; set; }
        public DateTime DtInsertimento { get; set; }
        public DateTime? DtUltimoAggiornamento { get; set; }
        public string? UtenteUltimoAggiornamento { get; set; }

        public virtual RacUserEntiFormatori RacUserEntiFormatori { get; set; }
        public virtual RacUserEntiValidatori RacUserEntiValidatori { get; set; }
        public virtual DatiResidenza DatiResidenza { get; set; }

        public virtual ICollection<ApplicationUserClaim> Claims { get; set; }
        public virtual ICollection<ApplicationUserLogin> Logins { get; set; }
        public virtual ICollection<ApplicationUserToken> Tokens { get; set; }
        public virtual ICollection<ApplicationUserRole> UserRoles { get; set; }
    }

}
