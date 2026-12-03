using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Models
{
    public class SiteConfig
    {
        #region Fields

        private readonly PinfoaDbContext dbContext;
        private ILogger<SiteConfig> logger;

        #endregion Fields

        #region Public Constructors

        public SiteConfig(PinfoaDbContext _dbContext, ILoggerFactory LoggerFactory)
        {
            dbContext = _dbContext;

            logger = LoggerFactory.CreateLogger<SiteConfig>();

            LoginExpireInMinutes = dbContext.DzClassification.Where(x => x.Codice == Constants.Dz_LoginExpireInMutes && x.Attivo).Select(x => x.Val0)?.FirstOrDefault() ?? 5;
        }

        #endregion Public Constructors

        #region Properties

        /// <summary>
        /// durata login
        /// </summary>
        public int LoginExpireInMinutes { get; set; }

        #endregion Properties
    }
}