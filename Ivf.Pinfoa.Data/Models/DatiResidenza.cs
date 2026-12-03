namespace Ivf.Pinfoa.Data.Model
{
    public class DatiResidenza : BaseTable
    {
        public DatiResidenza()
        {
            DatiIndirizzo = new Indirizzi();
        }
        public int IdResidenza { get; set; }
        public string? IdUser { get; set; }
        public int IdIndirizzo { get; set; }

        public virtual ApplicationUser ApplicationUser { get; set; }
        public virtual Indirizzi DatiIndirizzo { get; set; }
    }
}
