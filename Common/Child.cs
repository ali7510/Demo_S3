using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A3_OOP_DEMO
{
    public class Child : Parent
    {
        // default constructor
        public Child()
        {
            city = "Child City"; // Accessible as internal in here
        }
        
        public Child(int i, string n, string t, string a, string p, string c) : base(i, n, t, a, p, c)
        {
        }
        public override void SayHi()
        {
            Console.WriteLine("Hi, Iam the Child");
        }

        public new void Have()
        {
            Console.WriteLine("I have a Parent");
        }

        public override string ToString()
        {
            return base.ToString();
        }
    }
}
