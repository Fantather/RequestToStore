using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdpClientProj.Enums.ProductsEnum;

namespace UdpClientProj.ProductClass
{
    internal class Product
    {
        public string Name { get; set; } = "Not Name";
        public double Price { get; set; }
        public ProductsType productId { get; set; }
    }
}
