using System.Collections.ObjectModel;

namespace Ivf.Pinfoa.Data.Model
{
    public class RacUserEntiValidatori : BaseTable
    {
        public RacUserEntiValidatori()
        {
            EntiValidatori = new EntiValidatori();
        }

        public string IdUser { get; set; }
        public int IdEntiValidatori { get; set; }

        public virtual ApplicationUser User { get; set; }
        public virtual EntiValidatori EntiValidatori { get; set; }

    }
}
