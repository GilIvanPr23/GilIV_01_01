using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GilIV_01_01
{
    public partial class Form1 : Form
    {
        PitaniePotomok pitaniePotomok=new PitaniePotomok();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != string.Empty && textBox2.Text != string.Empty && textBox3.Text != string.Empty && textBox4.Text != string.Empty)
                {
                    if ((double.Parse(textBox2.Text) > 0 && double.Parse(textBox2.Text) < 50) && (double.Parse(textBox3.Text) > 0 && double.Parse(textBox3.Text) < 50) && (double.Parse(textBox4.Text) > 0 && double.Parse(textBox4.Text) < 50))
                    {
                        pitaniePotomok.product = textBox1.Text;
                        pitaniePotomok.kolBelka = double.Parse(textBox2.Text);
                        pitaniePotomok.kolUglevod = double.Parse(textBox3.Text);
                        pitaniePotomok.p = double.Parse(textBox4.Text);
                        pitaniePotomok.GetInfoo();
                    }
                    else
                    {
                        MessageBox.Show("Некоректные значения. Колличество белка, жира, углеводов не должно превышать 50 и меньше/равным нулю");
                    }
                }
                else MessageBox.Show("Заполните все данные");
            }
            catch
            {
                MessageBox.Show("Ошибка");
            }
        }
    }
}
