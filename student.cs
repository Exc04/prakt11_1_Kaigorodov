using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract11_Kaigorodov
{
    class student
    {
        public string name;
        public double rost;
        public double ves;
        public double eda;

        public student(double ves1)
        {
            ves = ves1;
        }

        public void Student1(double ves1)
        {
            ves = ves1;
        }

        public void SetEat(double eda1)
        {
            if (eda1 >= 10)
            {
                rost -= 2;
                ves += 0.5 * (eda1 * 1000 - 1800) / 1000;
            }
            else
            {
                if (eda1 > 5)
                {
                    rost -= 1;
                    ves += 0.7 * (eda1 * 1000 - 1600) / 1000;
                }
                else
                {
                    ves += eda1;
                }
            }
        }

        public double GetEat ()
        {
            return ves;
        }
    }
}
