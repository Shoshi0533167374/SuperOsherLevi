using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class Producer
    {
        public int Id { get; }
        public string Name { get; }

        public Producer(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}

