using Ivf.Pinfoa.Web.Utility;

namespace Ivf.Pinfoa.Test
{
    public class CodiceFiscaleUtilsTests
    {
        [Theory]
        [InlineData("Mario", "Rossi", "1980-05-15", 'M', "H501", "RSSMRA80E15H501Q")]
        [InlineData("Anna", "Bianchi", "1975-12-03", 'F', "F205", "BNCNNA75T43F205R")]
        public void CalcolaCodiceFiscale_Valido(string nome, string cognome, string dataNascita, char genere, string codiceIstat, string expected)
        {
            var dt = DateTime.Parse(dataNascita);
            var cf = CodiceFiscaleUtils.CalcolaCodiceFiscale(nome, cognome, dt, genere, codiceIstat);
            Assert.Equal(expected, cf);
        }

        [Theory]
        [InlineData("SNGHDP81T20Z2N2Y")]
        [InlineData("BNCNNA75T43F205R")]
        [InlineData("RTRCRS92P21F13NP")]
        public void ControlloFormaleOk_Valido(string cf)
        {
            Assert.True(CodiceFiscaleUtils.ControlloFormaleOk(cf));
        }

        [Theory]
        [InlineData("RSSMRA80E15H501Q", "Mario", "Rossi", "1980-05-15", 'M', "H501", true)]
        [InlineData("BNCNNA75T43F205R", "Anna", "Bianchi", "1975-12-03", 'F', "F205", true)]
        [InlineData("RSSMRA80E15H501U", "Luigi", "Verdi", "1980-05-15", 'M', "H501", false)]
        public void ControlloFormaleOk_Dettagliato(string cf, string nome, string cognome, string dataNascita, char genere, string codiceIstat, bool expected)
        {
            var dt = DateTime.Parse(dataNascita);
            var result = CodiceFiscaleUtils.ControlloFormaleOk(cf, nome, cognome, dt, genere, codiceIstat);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("", false)]
        [InlineData("1234567890123456", false)]
        [InlineData("RSSMRA80E15H501Z", false)]
        public void ControlloFormaleOk_NonValido(string cf, bool expected)
        {
            var result = CodiceFiscaleUtils.ControlloFormaleOk(cf);
            Assert.Equal(expected, result);
        }
    }
}
