using Common;

namespace A3_OOP_DEMO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parent p = new Parent(1, "Ahmed","Pilot");
            p.SayHi();
            p.Have();
            Console.WriteLine(p);
            Console.WriteLine("===================================");
            Child c = new Child();
            //c.name = "Child Name";// it's accessible only inside its assembly because it's internal
            c.title = "Hello";
            //c.city = "Child City"; invalid because it's only private inside this assembly
            c.SayHi();
            c.Have();
            Console.WriteLine(c);
            Child2 c2 = new Child2();
            //c2.city = "Cairo"; // invalid because it's private outside its assembly 
            c2.title = "Hello from Child2"; // valid
            //c2.address = "1st of May St."; // invalid becasue it's only private outside its assembly
        }
    }
}
