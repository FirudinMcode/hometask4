using hometask4;
using System;
using System.Text;

namespace hometask4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Dog dog1 = new Dog("Maçi", 3, "Hav Hav", "German Shepherd");
            Dog dog2 = new Dog("Əlövsət", 5, "Woooof", "Bulldog");

            Cat cat1 = new Cat("Məstan", 2, "Miyav", "Ağ");
            Cat cat2 = new Cat("Pispisi", 4, "Meooow", "Boz");

            Bird bird1 = new Bird("Namiq", 1, "Cik Cik", 12.5f);
            Bird bird2 = new Bird("Səma", 2, "Caaakk cakk", 9.3f);

            Animal[] animals = { dog1, dog2, cat1, cat2, bird1, bird2 };

            foreach (var animal in animals)
            {
                animal.GetInfo();
                Console.WriteLine(new string('-', 30));
            }
        }
    }
}
