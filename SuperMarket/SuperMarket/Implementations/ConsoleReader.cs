using SuperMarket.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Implementations
{
    internal class ConsoleReader : IReader
    {
        public string StringReader()
        {
            string? text = Console.ReadLine();
            while (text != null)
            {
                text = Console.ReadLine();
            }
            return text;
        }

        public int IntReader()
        {
            if (!int.TryParse(Console.ReadLine(), out int number))
            {
                throw new ArgumentException("The input must be integer");
            }
            return number;
        }
    }

}
