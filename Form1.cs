using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5
{
    public partial class Form1 : Form
    {
        private PizzaBuilder _builder;
        private PizzaDirector _director;
        private Pizza _lastPizza;

        public Form1()
        {
            InitializeComponent();

            _builder = new PizzaBuilder();
            _director = new PizzaDirector(_builder);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Будь ласка, оберіть піцу зі списку!");
                return;
            }

            string selectedRecipe = comboBox1.SelectedItem.ToString();

            if (selectedRecipe == "Маргарита") _director.MakeMargherita();
            else if (selectedRecipe == "Пеппероні") _director.MakePepperoni();
            else if (selectedRecipe == "Гавайська") _director.MakeHawaiian();

            Pizza finishedPizza = _builder.Build();
            _lastPizza = finishedPizza;
            ShowPizzaInListBox($"Рецепт Директора: {selectedRecipe}", finishedPizza);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _builder.Reset();

            if (comboBox2.SelectedItem != null)
            {
                _builder.SetDough(comboBox2.SelectedItem.ToString());
            }

            if (comboBox3.SelectedItem != null)
            {
                _builder.SetSauce(comboBox3.SelectedItem.ToString());
            }

            foreach (var item in checkedListBox1.CheckedItems)
            {
                _builder.AddTopping(item.ToString());
            }

            Pizza customPizza = _builder.Build();
            _lastPizza = customPizza;
            ShowPizzaInListBox("Кастомна піца (BUILDER)", customPizza);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_lastPizza == null)
            {
                MessageBox.Show("Спочатку приготуйте піцу (кнопка 1 або 2) - після цього з'явиться що клонувати!");
                return;
            }

            int count = (int)numericUpDown1.Value;
            listBox2.Items.Clear();
            listBox2.Items.Add($"=== Клонування прототипу x{count} ===");

            List<Pizza> clones = new List<Pizza>();
            for (int i = 0; i < count; i++)
            {
                Pizza clone = (Pizza)_lastPizza.Clone();
                clones.Add(clone);
                listBox2.Items.Add($"Клон #{i + 1}  (id об'єкта: {clone.GetHashCode()})");
                listBox2.Items.Add($"   Тісто: {clone.Dough}, Соус: {clone.Sauce}, Топінгів: {clone.Toppings.Count}");
            }

            if (clones.Count > 0)
            {
                clones[0].Toppings.Add("[додано лише в Клон №1]");
                listBox2.Items.Add("");
                listBox2.Items.Add("Перевірка незалежності копій:");
                listBox2.Items.Add($"  Клон #1 топінгів тепер: {clones[0].Toppings.Count}");
                listBox2.Items.Add($"  Оригінал топінгів: {_lastPizza.Toppings.Count} (не змінився)");
                if (clones.Count > 1)
                {
                    listBox2.Items.Add($"  Клон #2 топінгів: {clones[1].Toppings.Count} (не змінився)");
                }
            }
        }

        private void ShowPizzaInListBox(string title, Pizza pizza)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add($"=== {title} ===");
            listBox1.Items.Add($"Тісто: {pizza.Dough}");
            listBox1.Items.Add($"Соус: {pizza.Sauce}");
            listBox1.Items.Add("Топінги:");

            if (pizza.Toppings.Count > 0)
            {
                foreach (var topping in pizza.Toppings)
                {
                    listBox1.Items.Add($"  • {topping}");
                }
            }
            else
            {
                listBox1.Items.Add("  • Без додаткових топінгів");
            }
        }
    }
}
