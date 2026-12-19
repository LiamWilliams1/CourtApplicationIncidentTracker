using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal class IntegrationIncident : Incident
    {
        private string _sourceSystem = "";        
        public string SourceSystem
        {
            get
            {
                return _sourceSystem;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _sourceSystem = value.Trim();
                }
                else
                {
                    throw new ArgumentException(
                        "Source system must be a non-empty string.",
                        nameof(SourceSystem)
                    );
                }
            }
        }

        private string _targetSystem = "";
        public string TargetSystem
        {
            get
            {
                return _targetSystem;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _targetSystem = value.Trim();
                }
                else
                {
                    throw new ArgumentException(
                        "Target system must be a non-empty string.",
                        nameof(TargetSystem)
                    );
                }
            }
        }

        private string _messageType = "";
        public string MessageType
        {
            get
            {
                return _messageType;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _messageType = value.Trim();
                }
                else
                {
                    throw new ArgumentException(
                        "Message type must be a non-empty string.",
                        nameof(MessageType)
                    );
                }
            }
        }

        public IntegrationIncident(
            string incidentNumber,
            string description,
            int priority,
            int hoursOpen,
            int resolutionTarget,
            string sourceSystem,
            string targetSystem,
            string messageType)
            : base(
                incidentNumber,
                description,
                priority,
                hoursOpen,
                resolutionTarget)
        {
            SourceSystem = sourceSystem;
            TargetSystem = targetSystem;
            MessageType = messageType;
        }


    }

}
