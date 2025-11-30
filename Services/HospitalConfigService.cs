namespace HospitalSingletonApp.Services
{
    public sealed class HospitalConfigService
    {
        private static readonly Lazy<HospitalConfigService> _instance =
            new Lazy<HospitalConfigService>(() => new HospitalConfigService());

        public static HospitalConfigService Instance => _instance.Value;

        public string HospitalName { get; private set; }
        public string Address { get; private set; }
        public string WorkingHours { get; private set; }
        public string Theme { get; private set; }

        private HospitalConfigService()
        {
            HospitalName = "Cambridge General Hospital";
            Address = "12 Hills Road, Cambridge, UK";
            WorkingHours = "08:00 - 20:00";
            Theme = "Light";
        }

        public void SetTheme(string theme)
        {
            if (!string.IsNullOrWhiteSpace(theme))
            {
                Theme = theme;
            }
        }
    }
}
