using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8
{
    internal class Product:IComparable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public Product(int Id, string Name, double Price)
        {
            this.Id=Id;
            this.Name=Name;
            this.Price=Price;
        }

        public int CompareTo(object obj)
        {
            Product product = (Product)obj;
            if (Price > product.Price)
            {
                return 1;
            }
            else if (Price < product.Price)
            {
                return -1;
            }

            else return 0;
              
        }
        public override string ToString()
        {
            return $"{Id} ,{Name} ,{Price}";
        }

    }
}
