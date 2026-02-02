using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Interfaces
{
    internal interface ICustomerFactory
    {
        public Customer CreateCustomer(int id, string customerName, string customerPhoneNumber);
    }
}
