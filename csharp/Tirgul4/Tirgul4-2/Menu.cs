using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project4
{
    internal class Menu : IMenu
    {
        public string MakePasta()
        {
            return "Pasta is ready";
        }

        public string MakeLazania()
        {
            return "Lazania is ready";
        }
    }
}
