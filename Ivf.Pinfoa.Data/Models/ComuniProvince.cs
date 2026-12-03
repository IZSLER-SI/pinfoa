namespace Ivf.Pinfoa.Data.Model
{
    public class ComuniProvince : BaseTable
    {
        public int IdComuniProvince { get; set; }
        public string? CodiceProvincia { get; set; }
        public string? Provincia { get; set; }
        public string Comune { get; set; }
        public string CodiceCatastale { get; set; }
        public string Nazione { get; set; }
        public bool IsItalia { get; set; }
        public string CodiceRegione { get; set; }
        public string CodiceAreaPertinenza { get; set; }
        public bool FlagEsitinto { get; set; }

    }
}
