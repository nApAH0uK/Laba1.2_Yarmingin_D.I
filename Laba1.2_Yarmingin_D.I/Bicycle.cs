using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1._2_Yarmingin_D.I
{
    public class Bicycle : Vehicle
    {
        public Bicycle(double s, string n, int p) : base(s, n, p) { }
        public double GetTime(double distance, double wind) => distance / (speed + wind);
        public override string Info => $"{base.Info}, расход топлива: 0 л/100км (не потребляет)";
    }
}