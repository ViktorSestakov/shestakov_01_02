using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shestakov_01_02
{
    public class Vinchester : Computer
    {
        private double p; // объем винчестера

        public Vinchester (string Name, double Mhz, double Mb, double P) : base (Name, Mhz, Mb) // конструктор класса
        {
            this.p = P;
        }

        public double Qp() // рассчет Qp по формуле
        {
            if (p < 0)
            {
                return 0;
            }
            else
            {
                if (p > 1500)
                {
                    return Q_schet() - 0.5 * p;
                }
                else
                {
                    return Q_schet() + 0.8 * p;
                }
            }
        }

        public string Info() // вывод информации об объекте
        {
            return "Объем винчестера: " + p + "гб" + "\n" +
                   "Качество: " + Qp();
        }
    }
}
