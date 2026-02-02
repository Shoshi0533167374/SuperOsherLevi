using SuperMarket.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Interfaces
{
    internal interface INotificationFactory
    {
        public Notification CreateNoyification(string target, string content, List<Product> products, IWriter sendWay);
    }
}
