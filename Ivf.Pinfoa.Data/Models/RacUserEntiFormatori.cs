using System.Collections.ObjectModel;

namespace Ivf.Pinfoa.Data.Model
{
    public class RacUserEntiFormatori 
    {
        public RacUserEntiFormatori()
        {
            EntiFormatori = new EntiFormatori();
        }

        public string IdUser { get; set; }
        public int IdEntiFormatori { get; set; }
        public string CodiceRuoloSoggetto { get; set; }
        public bool Attivo { get; set; } = true;


        public virtual ApplicationUser User { get; set; }
        public virtual EntiFormatori EntiFormatori { get; set; }

    }
}
