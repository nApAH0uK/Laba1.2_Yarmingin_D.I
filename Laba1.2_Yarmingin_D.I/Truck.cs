using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1._2_Yarmingin_D.I
{
    public class Truck : Vehicle
    {
        private double fuelRate;
        private double cargo;

        public Truck(double s, string n, int p, double f, double c) : base(s, n, p)
        {
            fuelRate = f;
            cargo = c;
        }

        public override double GetTime(double distance) => distance / (speed * (1 - cargo * 0.02));
        public override double GetFuel(double distance) => (distance / 100) * fuelRate * (1 + cargo * 0.1);

        public override string Info => $"{base.Info}, расход топлива: {fuelRate} л/100км, груз: {cargo}т";
    }
}