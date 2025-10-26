using System;

namespace hometask4
{
    internal class Bird : Animal
    {
        public float WingLength { get; set; }

        public Bird(string name, int age, string sound, float wingLength)
            : base(name, age, sound)
        {
            if (wingLength <= 0)
            {
                Console.WriteLine("Qanad uzunluğu 0-dan böyük olmalıdır!");
                return;
            }

            WingLength = wingLength;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Qanad uzunluğu: {WingLength} sm");
        }
    }
}
