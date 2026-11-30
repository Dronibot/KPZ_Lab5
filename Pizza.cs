using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5
{
    public class Pizza : ICloneable
    {
        public string Dough { get; set; } = "Не обрано";
        public string Sauce { get; set; } = "Не обрано";
        public List<string> Toppings { get; set; } = new List<string>();

        public object Clone()
        {
            Pizza clone = (Pizza)this.MemberwiseClone();
            clone.Toppings = new List<string>(this.Toppings);
            return clone;
        }
    }
}
