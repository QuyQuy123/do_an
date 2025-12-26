namespace UniversityManagement.Middleware
{
    public class DigitalAppsAudience
    {
        private readonly IConfiguration _configuration;
        public DigitalAppsAudience(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public readonly string Name = "All digital resourses";
        public readonly string AudienceId = "AFD506D888A54947B2AD24B2A2D3041A";
        public readonly string Base64Secret = "IyrAkDob2KqGlO6IhrSrUJELhUckeQEPVpaePlS_Daq";
        public string TokenIssuer
        {
            get
            {
                return _configuration.GetValue<string>("AppSettings:TokenIssuer");
            }
        }

    }
}
