using A3_OOP_DEMO;

namespace Common
{
    public class Child2 : Parent
    {
        public Child2()
        {
            // these are the only members that cna be accessed outside its original assembly
            address = "No Address";
            title = "No Title";
            city = "No City"; // private here
        }
    }
}
