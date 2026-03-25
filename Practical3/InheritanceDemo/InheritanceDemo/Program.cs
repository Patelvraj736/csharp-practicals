using InheritanceDemo.Models;

namespace InheritanceDemo
{
    public class Program
    {
        static void Main()
        {
            Team SimTeam = new Team("SimTeam");
           
            //calling printInfo method
            Console.WriteLine(SimTeam.printInfo());
        }
    }
}