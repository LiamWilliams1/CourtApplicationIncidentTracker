

using ConsoleApp3;
using static System.Runtime.InteropServices.JavaScript.JSType;

IncidentManager manager = new IncidentManager();

Incident incident1 = new Incident(
    "INC-1001",
    "Unable to access ICMS",
    1,
    10,
    10
);
Incident incident2 = new Incident(
    "INC-1005",
    "Login failure",
    2,
    10,
    24
);
Incident incident3 = new Incident(
    "INC-1008",
    "Login failure",
    1,
    10,
    24
);

manager.AddIncident(incident1);
manager.AddIncident(incident2);
manager.AddIncident(incident3);

manager.AddIncident(new Incident(
    "INC-1004",
    "TRELIS integration failure",
    1,
    8,
    8
));

Incident testIncident = new Incident(
    "INC-2001",
    "Database connection failure",
    1,
    12,
    8
);

Console.WriteLine(manager.AddIncident(testIncident));
Console.WriteLine(manager.AddIncident(testIncident));
Console.WriteLine(manager.GetTotalIncidents());
Console.WriteLine(manager.GetTotalOverdueIncidents());
Console.WriteLine(manager.RemoveIncident("INC-2001"));
Console.WriteLine(manager.GetTotalIncidents());

DisplayWelcomeMessage();

foreach (Incident incident in manager.GetAllIncidents())
{
    incident.DisplayIncidentDetails();
}

Console.WriteLine($"Total Incidents: {manager.GetTotalIncidents()}");
 
string optionInput = string.Empty;
try
{
    Incident newTestIncident = new Incident(
        "INC-1005",
        "Login failure",
        99,
        10,
        24
    );

    manager.AddIncident(newTestIncident);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Unable to create incident: {ex.Message}");
}

while (true)
{
    string searchIncident = string.Empty;
    DisplayOptionsList();
    optionInput = Console.ReadLine()?.Trim().ToUpperInvariant();

    if (optionInput == "9")
    {
        Console.WriteLine("Exiting Incident Tracker.");
        break;
    }

    else if (optionInput == "1")
    {
        foreach (Incident incident in manager.GetAllIncidents())
        {
            incident.DisplayIncidentDetails();
        }

    }

    else if (optionInput == "2")
    {
        Console.WriteLine("What is the new incident number?");
        string? newIncidentNumber = Console.ReadLine()?.Trim().ToUpperInvariant();
        string validIncidentNumber = GetValidInput(newIncidentNumber).ToUpperInvariant();
        if (manager.IncidentExists(validIncidentNumber))
        {
            Console.WriteLine("An incident with that number already exists.");
            continue;
        }

        Console.WriteLine("Enter description:");
        string? newIncidentDesc = Console.ReadLine();
        string validIncidentDesc = GetValidInput(newIncidentDesc);
        Console.WriteLine("Enter priority: ");
        string? priority = Console.ReadLine();
        int validPriority = GetValidPriority(priority);
        Console.WriteLine("Enter hours open: ");
        string? hoursOpen = Console.ReadLine();
        int validHoursOpen = GetValidNumber(hoursOpen);
        Console.WriteLine("Enter resolution target: ");
        string? resolutionTarget = Console.ReadLine();
        int validResolutionTarget = GetValidNumber(resolutionTarget);


        try
        {
            Incident newIncident = new Incident(
            newIncidentNumber,
            validIncidentDesc,
            validPriority,
            validHoursOpen,
            validResolutionTarget
            );

            manager.AddIncident(newIncident);
            Console.WriteLine("Incident successfully added.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Unable to create incident: {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Invalid argument: {ex.Message}");

        }
    }

    else if (optionInput == "3")
    {
        Console.WriteLine("What is the incident number to remove?");
        string? incidentToRemove = Console.ReadLine()?.Trim().ToUpperInvariant();
        if
            (manager.RemoveIncident(incidentToRemove))
        {
            Console.WriteLine("Incident successfully removed.");
        }
        else
        {
            Console.WriteLine("Incident not found.");
        }

    }/*{
        Console.WriteLine("What is the incident number to remove?");

        string? incidentToRemove = Console.ReadLine()?.Trim().ToUpperInvariant();

        Incident? foundIncident = FindIncident(incidentslist, incidentToRemove);

        if (foundIncident != null)
        {
            incidentslist.Remove(foundIncident);
            Console.WriteLine("Incident successfully removed.");
        }
        else
        {
            Console.WriteLine("Incident not found.");
        }
    }*/

    else if (optionInput == "4")
    {
        Console.WriteLine("What incident number would you like to search for?");
        string? incidentToFind = Console.ReadLine()?.Trim().ToUpperInvariant();
        manager.FindIncident(incidentToFind)?.DisplayIncidentDetails();
        if (incidentToFind != null)
        {
            Console.WriteLine("Incident successfully found.");
            manager.FindIncident(incidentToFind)?.DisplayIncidentDetails();
        }
        else
        {
            Console.WriteLine("Incident not found.");
        }
    }
    /*{
        Console.WriteLine("What incident number would you like to search for?");
        string? incidentToFind = Console.ReadLine()?.Trim().ToUpperInvariant();
        Incident? foundIncident = FindIncident(incidentslist, incidentToFind);
        if (foundIncident != null)
        {
            Console.WriteLine("Incident successfully found.");
            foundIncident.DisplayIncidentDetails();
        }
        else
        {
            Console.WriteLine("Incident not found.");
        }
    }*/


    else if (optionInput == "5")
    {
        Console.WriteLine("What is the incident number to adjust priority for?");
        string? incidentToAdjust = Console.ReadLine()?.Trim().ToUpperInvariant();
        Incident? foundIncident = manager.FindIncident(incidentToAdjust);
        Console.WriteLine("What is the new priority?");
        if (foundIncident != null)
        {
            Console.WriteLine("Enter new priority: ");
            string? newPriority = Console.ReadLine();
            int validNewPriority = GetValidPriority(newPriority);
            try
            {
                foundIncident.ChangePriority(validNewPriority);
                Console.WriteLine("Incident priority successfully updated.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Unable to update prority: {ex.Message}");
            }

        }
        else
        {
            Console.WriteLine("Incident not found.");
        }


    }


    else if (optionInput == "6")
    {
        Console.WriteLine("What is the incident number to Update the Hours for?");
        string? incidentToAdjust = Console.ReadLine()?.Trim().ToUpperInvariant();
        Incident? foundIncident = manager.FindIncident(incidentToAdjust);
        Console.WriteLine("how many hours would you like to add?");
        if (foundIncident != null)
        {
            Console.WriteLine("Enter new hours: ");
            string? newHours = Console.ReadLine();
            int validNewHours = GetValidNumber(newHours);
            try
            {
                foundIncident.AddHours(validNewHours);
                Console.WriteLine("Incident hours successfully updated.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Unable to update hours: {ex.Message}");
            }

        }
        else
        {
            Console.WriteLine("Incident not found.");
        }

    }

    else if (optionInput == "7")
    {
        Console.WriteLine("Here is a list of all the overdue incidents:");
        int incidentsOverdue = manager.GetTotalOverdueIncidents();
        foreach (Incident incident in manager.GetAllIncidents())
        {
            if (incident.IsIncidentOverdue())
            {
                incident.DisplayIncidentDetails();
            }
        }
        Console.WriteLine($"Total Overdue Incidents: {incidentsOverdue}");
    }


    else if (optionInput == "8")
    {
        Console.WriteLine("Incident Statistics");
        Console.WriteLine("-------------------");
        Console.WriteLine($"Total Incidents: {manager.GetTotalIncidents()}");
        Console.WriteLine($"Total Overdue Incidents: {manager.GetTotalOverdueIncidents()}");
        Console.WriteLine($"Due Now: {manager.GetTotalDueNowIncidents()}");
        Console.WriteLine($"Within Target: {manager.GetTotalWithinTargetIncidents()}");
    }
    else
    {
        Console.WriteLine("Invalid option. Please select 1 to 8.");
    }

}

void DisplayOptionsList()
{
    Console.WriteLine("1. View all incidents");
    Console.WriteLine("2. Add an incident");
    Console.WriteLine("3. Remove an incident");
    Console.WriteLine("4. Search for an incident");
    Console.WriteLine("5. Adjust Incident Priority");
    Console.WriteLine("6. Update incident hours.");
    Console.WriteLine("7. View overdue incidents");
    Console.WriteLine("8. View incident statistics");
    Console.WriteLine("9. Exit");
    Console.WriteLine();
    Console.WriteLine("Select an option: ");
}
void DisplayWelcomeMessage()
{
    Console.WriteLine("Court Application Incident Tracker");
    Console.WriteLine();
}

int GetValidNumber(string input)
{
    bool hasInput = !string.IsNullOrWhiteSpace(input);
    while (!hasInput)
    {
        Console.WriteLine("Please enter a value.");
        input = Console.ReadLine();
        hasInput = !string.IsNullOrWhiteSpace(input);
    }

    bool isValid = int.TryParse(input, out int number)
                   && number >= 0;

    while (!isValid)
    {
        Console.WriteLine("Please enter a non-negative whole number.");
        input = Console.ReadLine();
        isValid = int.TryParse(input, out number)
                  && number >= 0;
    }

    return number;
}



int GetTotalIncidents(List<Incident> incidents)
{
    return incidents.Count;
}

int GetTotalDueNowIncidents(List<Incident> incidents)
{
    int totalDueNow = 0;
    foreach (Incident incident in incidents)
    {
        if (incident.GetIncidentStatus() == "Due Now")
        {
            totalDueNow++;
        }
    }
    return totalDueNow;
}

int GetTotalWithinTargetIncidents(List<Incident> incidents)
{
    int totalWithinTarget = 0;
    foreach (Incident incident in incidents)
    {
        if (incident.GetIncidentStatus() == "Within Target")
        {
            totalWithinTarget++;
        }
    }
    return totalWithinTarget;
}

bool IncidentExists(List<Incident> incidents, string incidentNumber)
{
    foreach (Incident incident in incidents)
    {
        if (incident.IncidentNumber == incidentNumber)
        {
            return true;
        }
    }
    return false;
}

Incident? FindIncident(List<Incident> incidents, string? incidentNumber)
{
    foreach (Incident incident in incidents)
    {
        if (incident.IncidentNumber == incidentNumber)
        {
            return incident;
        }
    }

    return null;
}

string GetValidInput (string input)
{
    string? userinput = input;
    while (string.IsNullOrWhiteSpace(userinput))
    {
        Console.WriteLine("Please enter a value.");
        userinput = Console.ReadLine();
    }
    return userinput.Trim();
}

int GetValidPriority(string input)
{
    bool hasInput = !string.IsNullOrWhiteSpace(input);
    while (!hasInput)
    {
        Console.WriteLine("Please enter a value.");
        input = Console.ReadLine();
        hasInput = !string.IsNullOrWhiteSpace(input);
    }

    bool isValid = int.TryParse(input, out int number)
                   && number >= 1 && number <= 3;

    while (!isValid)
    {
        Console.WriteLine("Please enter a priority between 1 and 3.");
        input = Console.ReadLine();
        isValid = int.TryParse(input, out number)
                  && number >= 1 && number <= 3 ;
    }

    return number;
}

void TestIncidentValidation(Incident incident) 
{
    try
    {
        incident.ChangePriority(99);
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Unable to update prority: {ex.Message}");
    }

    try
    {
        incident.AddHours(-5);
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Unable to update hours: {ex.Message}");
    }

    try
    {
        incident.UpdateDescription("");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Unable to update description: {ex.Message}");
    }

    try
    {
        incident.ChangeResolutionTarget(-10);
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Unable to update resolution target: {ex.Message}");
    }

    incident.DisplayIncidentDetails();



}