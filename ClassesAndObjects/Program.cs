namespace ClassesAndObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car c1 = new Car();
            c1.Model = "Ford";
            c1.Speed = 50;

            var c2 = new Car("BMW", 60);

            var c3 = new Car("Dacia");

            c2.AccSpeed(20);
            Console.WriteLine("Speed after accelerate is: " + c2.Speed);

            var acceptedModels = CarHelper.GetAcceptedModels();

            string model = Console.ReadLine();

            if (!acceptedModels.Contains(model))
            {
                Console.WriteLine("We don't accept that model!");
                model = Console.ReadLine(); 
            }

            Car c4 = new Car(model);
            Console.WriteLine(c4.Model); 


        }
    }
}
