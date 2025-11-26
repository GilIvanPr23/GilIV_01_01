using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GilIV_01_01
{
    public class PitaniePotomok : Pitanie
    {
        public double p; //Жиров в продукте
        public PitaniePotomok() //конструктор
        {


        }

       public double GetQp() //получение качества Qp
        {
            double Qp;
            if (p >= 0)
            {
                if (p >= 0 && p <= 20)
                {
                    Qp = GetQ() * 1.2 + p * 9;
                    return Qp;
                }
                else
                {
                    Qp = GetQ() * 1.5 + p * 10;
                    return Qp;
                }
            }
            else
            {
                MessageBox.Show("Ошибка, колличество жиров должно быть больше 0");
                Qp = 0;
                return Qp;
            }

        }

       public void GetInfoo() //вывести данные о продукте
        {
            MessageBox.Show($"Продукт: {product}, Кол. белка: {kolBelka}, Кол. углеводов: {kolUglevod}, Кол жиров. {p} {GetQ()}");
        }
    }

}
