using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5
{
    public class PizzaDirector
    {
        private readonly IPizzaBuilder _builder;

        public PizzaDirector(IPizzaBuilder builder)
        {
            _builder = builder;
        }

        public void MakeMargherita()
        {
            _builder.Reset()
                    .SetDough("Тонке класичне")
                    .SetSauce("Томатний")
                    .AddTopping("Моцарела")
                    .AddTopping("Базилік");
        }

        public void MakePepperoni()
        {
            _builder.Reset()
                    .SetDough("Сирний борт")
                    .SetSauce("Томатний")
                    .AddTopping("Моцарела")
                    .AddTopping("Пепероні");
        }

        public void MakeHawaiian()
        {
            _builder.Reset()
                    .SetDough("Пишне")
                    .SetSauce("Часниковий")
                    .AddTopping("Моцарела")
                    .AddTopping("Шинка")
                    .AddTopping("Ананас");
        }
    }
}
