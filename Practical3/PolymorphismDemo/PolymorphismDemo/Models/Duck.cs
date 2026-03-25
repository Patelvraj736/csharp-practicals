namespace PolymorphismDemo.Models
{
    public class Duck : Bird
    {
        //method will be overriden
        public override void Voice()
        {
            Console.WriteLine("Quack Quack");
        }
    }
}
