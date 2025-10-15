using MunicipalServicesApplication.Models;
using System.Collections.Generic;

namespace MunicipalServicesApplication.Data
{
    public static class DataManager
    {
        // A list to store all submitted issue reports
        public static List<IssueReport> AllIssueReports = new List<IssueReport>();

        // A single instance of our citizen to track their score
        public static Citizen CurrentCitizen = new Citizen();
    }
}