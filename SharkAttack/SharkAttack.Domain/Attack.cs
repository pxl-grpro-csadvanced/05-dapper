using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharkAttack.Domain
{
    public class Attack
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string Country { get; set; }
        public string Area { get; set; }
        public string Location { get; set; }
        public string Activity { get; set; }
        public string Name { get; set; }
        public char Sex { get; set; }
        public int Age { get; set; }
        public string Injury { get; set; }
        public char Fatal { get; set; }
        public string Species { get; set; }

        //public Attack(int id, DateTime date, string type, string country, string area, string location, string activity, string name, char sex, int age, string injury, char fatal, string species)
        public Attack(System.Int32 id, System.DateTime date, System.Int32 year, System.String type, System.String country, System.String area, System.String location, System.String activity, System.String name, System.String sex, System.String age, System.String injury, System.String fatal, System.String time, System.String species)
        {
            Id = id;
            Date = date;
            Type = type;
            Country = country;
            Area = area;
            Location = location;
            Activity = activity;
            Name = name;
            Sex = sex[0];
            Age = string.IsNullOrEmpty(age) ? 0 : int.Parse(age);
            Injury = injury;
            Fatal = fatal[0];
            Species = species;
        }

        public override string ToString()
        {
            return $"{$"{Date.ToShortDateString()}".PadRight(10)} - {Country} {Area} {Location}\n" +
                $"\tVictim: {Name} ({Age}) - {Sex} - {Activity}\n" +
                $"\tInjury: {Injury}\n";
        }
    }
}
