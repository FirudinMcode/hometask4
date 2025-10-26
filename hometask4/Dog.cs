using System;

namespace hometask4
{
    internal class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string sound, string breed)
            : base(name, age, sound)
        {
            if (string.IsNullOrWhiteSpace(breed))
            {
                Console.WriteLine("Cins boş ola bilməz!");
                return;
            }

            Breed = breed;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Cins: {Breed}");
        }
    }
}
