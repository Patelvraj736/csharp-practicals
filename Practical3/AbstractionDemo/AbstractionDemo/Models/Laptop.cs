namespace AbstractionDemo.Models
{
    public class Laptop
    {
        private string brand;
        private string model;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        /// <summary>
        /// It will print Brand and Model
        /// </summary>
        public void LaptopDetails()
        {
            Console.WriteLine("Brand : " + Brand);
            Console.WriteLine("Model : " + Model);
        }
        /// <summary>
        /// Its is private method and will not return anything
        /// </summary>
        private void MotherBoardInfo()
        {
            Console.WriteLine("MotherBoard Information");
        }
    }
}
