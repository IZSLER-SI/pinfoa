using Newtonsoft.Json;

namespace Ivf.Pinfoa.Web.Models
{
    public class SpidPostReturn
    {
        [JsonProperty(PropertyName = "FiscalNumber")]
        public string FiscalNumber { get; set; }

        [JsonProperty(PropertyName = "Created")]
        public char Created { get; set; }
    }
}