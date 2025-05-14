using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Utils
{
    public class NameGenerator
    {
        public string[] Names { get; }

        public NameGenerator()
        {
            Names = new string[]
            {
                "Adam", "Adrian", "Albert", "Aleksander", "Andrzej",
                "Bartłomiej", "Bartosz", "Błażej", "Bogdan", "Cezary",
                "Daniel", "Dariusz", "Dominik", "Edward", "Emil",
                "Ernest", "Eryk", "Filip", "Franciszek", "Gabriel",
                "Grzegorz", "Henryk", "Hubert", "Igor", "Jacek",
                "Jakub", "Jerzy", "Justyn", "Kacper", "Kamil",
                "Karol", "Kazimierz", "Konrad", "Krzysztof", "Leon",
                "Leszek", "Lucjan", "Maksymilian", "Marcin", "Mariusz",
                "Mateusz", "Michał", "Norbert", "Oskar", "Patryk",
                "Rafał", "Robert", "Sebastian", "Szymon", "Tomasz"
            };
        }

        public string Generate()
        {
            Random random = new Random();
            return Names[random.Next(Names.Length)];
        }
    }
}
