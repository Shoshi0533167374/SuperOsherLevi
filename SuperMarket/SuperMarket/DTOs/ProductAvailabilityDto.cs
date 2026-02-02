using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.DTOs
{
    internal class ProductAvailabilityDto
    {
        public string Name { get; }
        public bool IsInStock { get; }

        public ProductAvailabilityDto(string name, bool isInStock)
        {
            Name = name;
            IsInStock = isInStock;
        }
    }
}

