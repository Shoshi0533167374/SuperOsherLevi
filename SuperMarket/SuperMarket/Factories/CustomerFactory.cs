using SuperMarket.Interfaces;
using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Factories
{
    internal class CustomerFactory : ICustomerFactory
    {
        public Customer CreateCustomer(int id, string customerName, string customerPhoneNumber)
        {
            return new Customer(id, customerName, customerPhoneNumber);
        }
    }
}
