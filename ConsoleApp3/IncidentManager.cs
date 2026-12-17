using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class IncidentManager
    {
        private readonly List<Incident> _incidents =
            new List<Incident>();

        public bool AddIncident(Incident incident)
        {
            if (incident == null)
            {
                throw new ArgumentNullException(
                    nameof(incident),
                    "Incident cannot be null."
                );
            }

            if (IncidentExists(incident.IncidentNumber))
            {
                return false;
            }

            _incidents.Add(incident);
            return true;
        }


        public bool RemoveIncident(string? incidentNumber)
        {
            Incident? incidentToRemove = FindIncident(incidentNumber);
            if (incidentToRemove != null)
            {
                _incidents.Remove(incidentToRemove);
                return true;
            }
            return false;
        }

        public bool IncidentExists(string incidentNumber)
        {
            return FindIncident(incidentNumber) != null;
        }
        public Incident? FindIncident(string? incidentNumber)
        {
            foreach (Incident incident in _incidents)
            {
                if (incident.IncidentNumber ==
    incidentNumber?.Trim().ToUpperInvariant())
                {
                    return incident;
                }
            }

            return null;
        }

        public int GetTotalIncidents()
        {
            return _incidents.Count;
        }

        public int GetTotalOverdueIncidents()
        {
            int totalOverdue = 0;
            foreach (Incident incident in _incidents)
            {
                if (incident.GetIncidentStatus() == "Overdue")
                {
                    totalOverdue++;
                }
            }
            return totalOverdue;
        }
        public int GetTotalDueNowIncidents()
        {
            int totalDueNow = 0;
            foreach (Incident incident in _incidents)
            {
                if (incident.GetIncidentStatus() == "Due Now")
                {
                    totalDueNow++;
                }
            }
            return totalDueNow;
        }

        public int GetTotalWithinTargetIncidents()
        {
            int totalWithinTarget = 0;
            foreach (Incident incident in _incidents)
            {
                if (incident.GetIncidentStatus() == "Within Target")
                {
                    totalWithinTarget++;
                }
            }
            return totalWithinTarget;
        }

        public IReadOnlyList<Incident> GetAllIncidents()
        {
            return _incidents.AsReadOnly();
        }
    }
}
