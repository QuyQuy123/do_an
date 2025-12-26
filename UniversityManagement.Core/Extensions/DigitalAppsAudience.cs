using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityManagement.Core.Extensions
{
    public class DigitalAppsAudience
    {
        private readonly IConfiguration _configuration;
        public DigitalAppsAudience(IConfiguration configuration)
        {
            _configuration = configuration;
        }

       
        public string Issuer
		{
            get
            {
                return _configuration.GetValue<string>("JWTSettings:TokenIssuer");
            }
        }

    }
}
