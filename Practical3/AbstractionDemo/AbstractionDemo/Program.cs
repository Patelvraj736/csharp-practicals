using AbstractionDemo.Models;

namespace AbstractionDemo
{
    public class Program
    {
        static void Main()
        {
            Laptop laptop = new Laptop();
            laptop.Brand = "Asus";
            laptop.Model = "VivoBook";
            laptop.LaptopDetails();
            //this will give error
            laptop.MotherBoardInfo();
        }
    }
}
