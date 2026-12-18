namespace ConsoleApp3
{
    internal class ApplicationIncident : Incident
    {
        public string ApplicationName { get; private set; }

        public ApplicationIncident(
            string incidentNumber,
            string description,
            int priority,
            int hoursOpen,
            int resolutionTarget,
            string applicationName,
            string applicationVersion)
            : base(
                incidentNumber,
                description,
                priority,
                hoursOpen,
                resolutionTarget)
        { 
            ApplicationName = applicationName;
            ApplicationVersion = applicationVersion;
            if (string.IsNullOrWhiteSpace(applicationName))
            {
                throw new ArgumentException(
                    "Application name must be a non-empty string.",
                    nameof(applicationName)
                );
            }
            ApplicationName = applicationName.Trim();
        }

        private string _applicationVersion = "";

        public string ApplicationVersion
        {
            get
            {
                return _applicationVersion;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _applicationVersion = value.Trim();
                }
                else
                {
                    throw new ArgumentException(
                        "Application version must be a non-empty string.",
                        nameof(ApplicationVersion)
                    );
                }
            }
        }
    }
}