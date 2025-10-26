using System;

namespace hometask4
{
    internal class Cat : Animal
    {
        public string Color { get; set; }

        public Cat(string name, int age, string sound, string color)
            : base(name, age, sound)
        {
            if (string.IsNullOrWhiteSpace(color))
            {
                Console.WriteLine("Rəng boş ola bilməz!");
                return;
            }

            Color = color;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Rəng: {Color}");
        }
    }
}
