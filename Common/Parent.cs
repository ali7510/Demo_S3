using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A3_OOP_DEMO
{
    public class Parent
    {
        // all access modifiers
        private int id; // not inherited in child class
        internal string name; // inheritied & accessible within the same assembly in child class
        public string title; // inherited & accessible inside and outide the assembly

        protected string address; // inherited as private inside and outside assembly
        private protected string phone; // inherited as private inside the same assembly only
        internal protected string city; // inherited as internal inside the same assembly and as private outside the assembly

        // default constructor
        public Parent() 
        {
            id = 0;
            name = "No Name";
            title = "No Title";
            address = "No Address";
            phone = "No Phone";
            city = "No City";
        }
        // the first parameterized constructor
        public Parent(int i, string n, string t)
        {
            id = i;
            name = n;
            title = t;
            address = "Egypt";
            phone = "0123456789";
            city = "Aswan";
        }

        // the second parameterized constructor
        // constructor chaining within the same class
        public Parent(int i , string n, string t, string a, string p, string c): this(i, n, t) 
        {
            address = a;
            phone = p;
            city = c;
        }

        public virtual void SayHi()
        {
            Console.WriteLine("Hi, Iam the Parent");
        }

        public void Have()
        {
            Console.WriteLine("I have a Child");
        }

        public override string ToString()
        {
            return $"Id = {id}, Name = {name}, Title = {title}, Address = {address}, Phone = {phone}, City = {city}";
        }


    }
}
