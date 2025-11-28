using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1._2_Yarmingin_D.I
{
    public class Car : Vehicle
    {
        private double fuelRate;

        public Car(double s, string n, int p, double f) : base(s, n, p)
        {
            fuelRate = f;
        }

        public override double GetFuel(double distance) => (distance / 100) * fuelRate;
        public override string Info => $"{base.Info}, расход топлива: {fuelRate} л/100км";
    }
}