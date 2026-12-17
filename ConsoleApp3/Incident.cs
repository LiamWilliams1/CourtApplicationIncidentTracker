using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.WebRequestMethods;

namespace ConsoleApp3
{
    internal class Incident
    {

        /*private string _incidentNumber = "";*/
        public string IncidentNumber { get; }

        /*public string IncidentNumber
        {
            get
            {
                return _incidentNumber;
            }

            private set
            {
                if (value.Length > 0 && !string.IsNullOrWhiteSpace(value))
                {
                    _incidentNumber = value;
                }
                else
                {
                    throw new ArgumentException(
                        nameof(IncidentNumber),
                         "Incident Number must be a non-empty string."
                    );
                }
            }
        }*/

        private string _description = "";

        public string Description
        {
            get
            {
                return _description;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value.Trim();
                }
                else
                {
                    throw new ArgumentException(
                        "Description must be a non-empty string.",
                        nameof(Description)
                    );
                }
            }
        }
        private int _resolutionTarget;

        public int ResolutionTarget
        {
            get
            {
                return _resolutionTarget;
            }

            private set
            {
                if (value >= 0)
                {
                    _resolutionTarget = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(ResolutionTarget),
                         "Resolution Target must be a non-negative integer."
                    );
                }
            }
        }
        private int _hoursOpen;

        public int HoursOpen
        {
            get
            {
                return _hoursOpen;
            }

            private set
            {
                if (value >= 0)
                {
                    _hoursOpen = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(HoursOpen),
                        "Hours Open must be a non-negative integer."
                    );
                }
            }
        }
        private int _priority;

        public int Priority
        {
            get
            {
                return _priority;
            }

            private set
            {
                if (value >= 1 && value <= 3)
                {
                    _priority = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(Priority),
                        "Priority must be between 1 and 3."
                    );
                }
            }
        }


        public Incident(string incidentNumber, string description,
                        int priority, int hoursOpen, int resolutionTarget)
        {
            if (string.IsNullOrWhiteSpace(incidentNumber))
            {
                throw new ArgumentException(
                    "Incident number cannot be empty.",
                    nameof(incidentNumber)
                );
            }

            IncidentNumber = incidentNumber.Trim().ToUpperInvariant();

            Description = description;
            Priority = priority;
            HoursOpen = hoursOpen;
            ResolutionTarget = resolutionTarget;
        }

        public void DisplayIncidentDetails()
        {
            Console.WriteLine($"Incident Number: {IncidentNumber}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Priority: {Priority}");
            Console.WriteLine($"Hours Open: {HoursOpen}");
            Console.WriteLine($"Resolution Target: {ResolutionTarget}");
            Console.WriteLine($"Status: {GetIncidentStatus()}");
            Console.WriteLine($"Hours Overdue: {CalculateTimeDifference()}");
            Console.WriteLine($"The incident is Overdue: {IsIncidentOverdue()}");
            Console.WriteLine();
        }
        public bool IsIncidentOverdue()
        {
            return CalculateTimeDifference() > 0;
        }

        public int CalculateTimeDifference()
        {
            int hoursOverdue = HoursOpen - ResolutionTarget;

            return hoursOverdue;
        }

        public string GetIncidentStatus()
        {
            int timeDifference = CalculateTimeDifference();

            if (timeDifference > 0)
            {
                return "Overdue";
            }
            else if (timeDifference == 0)
            {
                return "Due Now";
            }
            else
            {
                return "Within Target";
            }
        }

        public void ChangePriority(int newPriority)
        {
            Priority = newPriority;   
        }

        public void AddHours(int additionalHours)
        {
            if (additionalHours >= 0)
            {
                HoursOpen += additionalHours;
            }
            else
            {
                throw new ArgumentOutOfRangeException(
                    nameof(additionalHours),
                    "Additional hours must be zero or a positive integer."
                );
            }
        }
        public void UpdateDescription(string newDescription) 
        {
            Description = newDescription;
        }
        public void ChangeResolutionTarget(int newTarget)
        {
            ResolutionTarget = newTarget;
        }
    }
}

