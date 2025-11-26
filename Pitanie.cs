using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GilIV_01_01
{
    public class Pitanie
    {
        public string product; //название продукта
        public double kolBelka; //количество белка
        public double kolUglevod; //количество углевода

        public Pitanie(string product, double kolBelka, double kolUglevod) //конструктор
        {
            this.product = product;
            this.kolBelka = kolBelka;
            this.kolUglevod = kolUglevod;
        }

        public Pitanie() //конструктор для класса наследника
        {

        }

        public double GetQ() //получить качества Q
        {
            double Q = kolUglevod * 8 + kolBelka * 5;
            return Q;
        }

        public void GetInfo() //вывести данные о продукте
        {
            MessageBox.Show($"Продукт: {product}, Кол. белка: {kolBelka}, Кол. углеводов: {kolUglevod}, {GetQ()}");
        }


    }
}
