using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shestakov_01_02
{
    public class Computer
    {
        private string name; // наименование
        private double mhz_cpu; // тактовая частота процессора
        private double mb_ram; // объем оперативной памяти

        public Computer(string Name, double Mhz, double Mb) // конструктор класса
        {
            this.name = Name;
            this.mhz_cpu = Mhz;
            this.mb_ram = Mb;
        }

        public double Q_schet() // рассчет Q по формуле
        {
            return (0.5 * mhz_cpu) / mb_ram;
        }

        public string Info() // вывод информации об объекте
        {
            return "Наименование: " + name + "\n" +
                   "Тактовая частота ЦП: " + mhz_cpu + "мгц" + "\n" +
                   "Объем ОЗУ: " + mb_ram + "мб" + "\n" +
                   "Качество: " + Q_schet();
        }
    }
}
