using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5
{
    public interface IPizzaBuilder
    {
        IPizzaBuilder Reset();
        IPizzaBuilder SetDough(string dough);
        IPizzaBuilder SetSauce(string sauce);
        IPizzaBuilder AddTopping(string topping);
        Pizza Build();
    }
}
