using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Interfaces
{
    internal interface IWriter
    {
        public void Write(string text);
        public void NewLine();
        public void Clear();
    }
}
