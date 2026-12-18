using System;
using System.Collections.Generic;
using System.Text;

namespace VanocniDilna
{
    internal class Present
    {
        public Present(string name, int price)
        {
            Name = name;
            Price = price;
        }

        public string Name { get; set; }
        public int Price { get; set; }
    }
}
