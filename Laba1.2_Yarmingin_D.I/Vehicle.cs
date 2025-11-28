using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1._2_Yarmingin_D.I
{
    public abstract class Vehicle
    {
        protected double speed;
        protected string name;
        protected int passengers;

        public Vehicle(double s, string n, int p)
        {
            speed = s;
            name = n;
            passengers = p;
        }

        public virtual double GetTime(double distance) => distance / speed;
        public virtual double GetFuel(double distance) => 0;

        public virtual string Info => $"{name}, скорость: {speed} км/ч, пассажиры: {passengers}";
    }
}