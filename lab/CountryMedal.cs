using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab
{
    internal class CountryMedal
    {
        public string countryName;   
        public int athleteCount;    
        public int gold;           
        public int silver;        
        public int bronze;          

        public CountryMedal(string name)
        {
            this.countryName = name;
        }

        public CountryMedal(string name, int athletes)
        {
            this.countryName = name;
            this.athleteCount = athletes;
        }

        public CountryMedal(string name, int athletes, int g, int s, int b)
        {
            this.countryName = name;
            this.athleteCount = athletes;
            this.gold = g;
            this.silver = s;
            this.bronze = b;
        }

        public string GetInformation()
        {
            string info;
            info = "Країна: " + this.countryName +
                   "; Спортсменів: " + this.athleteCount.ToString() +
                   "; Медалі: З-" + this.gold.ToString() +
                   ", С-" + this.silver.ToString() +
                   ", Б-" + this.bronze.ToString() +
                   Environment.NewLine; 
            return info;
        }
    }
}