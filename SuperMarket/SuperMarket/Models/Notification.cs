using SuperMarket.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Models
{
    internal class Notification
    {
        public string Target { get; }
        public string Content { get; }
        public IReadOnlyCollection<Product> Products { get; }
        private readonly IWriter _sendWay;

        public Notification(string target, string content, List<Product> products, IWriter sendWay)
        {
            Target = target;
            Content = content;
            Products = products;
            _sendWay = sendWay;
        }
        public  void Send()
        {
            if (_sendWay == null)
            {
                return;
            }
            _sendWay.Write(Content);
        }
    }
}
