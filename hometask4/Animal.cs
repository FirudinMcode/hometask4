using System;

namespace hometask4
{
    internal class Animal
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sound { get; set; }

        public Animal(string name, int age, string sound)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ad boş ola bilməz!");
                return;
            }

            if (age <= 0)
            {
                Console.WriteLine("Yaş 0-dan böyük olmalıdır!");
                return;
            }

            if (string.IsNullOrWhiteSpace(sound))
            {
                Console.WriteLine("Səs boş ola bilməz!");
                return;
            }

            Name = name;
            Age = age;
            Sound = sound;
        }

        public virtual void GetInfo()
        {
            Console.WriteLine($"Ad: {Name}");
            Console.WriteLine($"Yaş: {Age}");
            Console.WriteLine($"Səs: {Sound}");
        }
    }
}
