using System.Globalization;
using CsvHelper.Configuration;

namespace Ivf.Pinfoa.Web.Models;

public class SoggettiFormatiCsv
{
    public required string CodiceFiscale { get; set; }
    public required string Nome { get; set; }
    public required string Cognome { get; set; }
    public DateOnly DataSuperamentoCorso { get; set; }
    public int Esito { get; set; }

}

public sealed class SoggettiFormatiCsvMap : ClassMap<SoggettiFormatiCsv>
{
    public SoggettiFormatiCsvMap()
    {
        Map(m => m.CodiceFiscale).Index(0);
        Map(m => m.Nome).Index(1);
        Map(m => m.Cognome).Index(2);
        Map(m => m.DataSuperamentoCorso)
            .Index(3)
            .TypeConverterOption.Format("dd/MM/yyyy");
        Map(m => m.Esito).Ignore();
    }
}