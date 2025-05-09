using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Utils
{
    public class SurnameGenerator
    {
        public string[] Surnames { get; }

        public SurnameGenerator()
        {
            Surnames = new string[]
            {
                "Nowak", "Kowalski", "Wiśniewski", "Wójcik", "Kowalczyk",
                "Kamiński", "Lewandowski", "Zieliński", "Szymański", "Woźniak",
                "Dąbrowski", "Kozłowski", "Jankowski", "Mazur", "Wojciechowski",
                "Kwiatkowski", "Krawczyk", "Kaczmarek", "Piotrowski", "Grabowski",
                "Zając", "Pawłowski", "Michalski", "Nowakowski", "Adamczyk",
                "Duda", "Wieczorek", "Jabłoński", "Król", "Majewski",
                "Olszewski", "Stępień", "Malinowski", "Jaworski", "Pawlak",
                "Górski", "Kruk", "Kubiak", "Wróbel", "Baran",
                "Łuczak", "Witkowski", "Walczak", "Ostrowski", "Sawicki",
                "Sikora", "Zawadzki", "Wasilewski", "Chmielewski", "Czarnecki"
            };
        }

        public string Generate()
        {
            Random random = new Random();
            return Surnames[random.Next(Surnames.Length)];
        }
    }
}
