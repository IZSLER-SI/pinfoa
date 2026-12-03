using CsvHelper.Configuration.Attributes;

namespace Ivf.Pinfoa.Web.Models.Bean;

public class SoggettiFormatiBean
{
    public string? Id { get; set; }
    [Index(0)]
    public string? CodiceFiscale { get; set; }
    [Index(1)]
    public string? Nome { get; set; }
    [Index(2)]
    public string? Cognome { get; set; }
    [Index(3)]
    public DateTime? DtSuperamentoCorso { get; set; }
    [Index(4)]
    public DateTime? DtScadenzaFormazione { get; set; }
    [Index(5)]
    public string? IdEnteFormatore { get; set; }
    [Index(6)]
    public string? Aree { get; set; }
    [Index(7)]
    public string? Destinatario { get; set; }
    [Index(8)]
    public string? GruppoAnimale { get; set; }
    [Index(9)]
    public string? Titolo { get; set; }
    public string? NomeEnteFormatore { get; set; }
    public string? DataSuperamentoCorso { get; set; }
    public string? DataScadenzaFormazione { get; set; }
    public string? IdProgrammaFormativo { get; set; }
    public string? IdNorma { get; set; }
    public string? Norma { get; set; }
    public string? NormaBreve { get; set; }
}