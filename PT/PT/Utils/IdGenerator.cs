using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Utils
{
    public class IdGenerator
    {
        private static int _currentId = 0;

        public static int Generate()
        {
            return ++_currentId;
        }
    }
}
