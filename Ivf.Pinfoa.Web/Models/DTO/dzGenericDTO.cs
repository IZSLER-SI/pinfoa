namespace Ivf.Pinfoa.Web.Models.DTO
{
    public class dzGenericDTO
    {
        #region Public Constructors

        public dzGenericDTO()
        {
        }

        #endregion Public Constructors

        #region Properties

        public int Id { get; set; }
        public string Codice { get; set; }
        public string Valore { get; set; }
        public bool StatoAttivo { get; set; }

        #endregion Properties
    }
}