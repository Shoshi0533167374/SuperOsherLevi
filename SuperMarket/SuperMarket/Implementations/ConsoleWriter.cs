using SuperMarket.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Implementations
{
    internal class ConsoleWriter : IWriter
    {
        public void Clear()
        {
            Console.Clear();
        }

        public void NewLine()
        {
            Console.WriteLine(Environment.NewLine);
        }

        public void Write(string text)
        {
            Console.WriteLine(text);
        }
    }
}
