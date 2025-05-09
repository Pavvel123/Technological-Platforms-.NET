using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Utils
{
    public class PositionGenerator
    {
        public string[] Positions { get; }

        public PositionGenerator()
        {
            Positions = new string[]
            {
                "Software Engineer",
                "DevOps Engineer",
                "Frontend Developer",
                "Backend Developer",
                "Full Stack Developer",
                "QA Engineer",
                "Product Manager",
                "UX/UI Designer",
                "Data Scientist",
                "System Administrator"
            };
        }

        public string Generate()
        {
            Random random = new Random();
            return Positions[random.Next(Positions.Length)];
        }
    }
}
