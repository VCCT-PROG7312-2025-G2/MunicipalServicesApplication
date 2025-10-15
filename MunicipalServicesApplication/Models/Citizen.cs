using System.Collections.Generic;

namespace MunicipalServicesApplication.Models
{
    public class Citizen
    {
        public int Points { get; set; }
        public List<string> Badges { get; set; }

        public Citizen()
        {
            Points = 0;
            Badges = new List<string>();
        }
    }
}