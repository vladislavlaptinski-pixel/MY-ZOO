using System;
using System.Collections.Generic;

namespace Zoopark
{
    interface IAnimal
    {
        string Name { get; set; }
        int Energy { get; set; }

        void Feed();
        void Stroke();
    }
    class Lion : IAnimal
    {
        public string Name { get; set; }
        public int Energy { get; set; }

        public Lion(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }

        public void Feed()
        {
            if (Energy > 90)
            {
                Energy = 100;
                Console.WriteLine($"{Name} полностью сыт(а) {Energy}");
            }
            else
            {
                Energy += 10;
                Console.WriteLine($"{Name} покормлен(а) {Energy}");
            }
        }
           public void Stroke()
        {
            Console.WriteLine($"Лев {Name} издал(а) звук 'Grrrrrrr-rrrr'");
        }
    }
 class  Elephant : IAnimal
    {
        public string Name { get; set; }
        public int Energy { get; set; }

        public Elephant(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }

        public void Feed()
        {
            if (Energy > 99)
            {
                Energy = 100;
                Console.WriteLine($"{Name} полностью сыт(а) {Energy}");
            }
            else
            {
                Energy += 10;
                Console.WriteLine($"{Name} покормлен(а) {Energy}");
            }
        }

        public void Stroke()
        {
            Console.WriteLine($"Слон {Name} издал(а) звук 'YYYYYYYYYYYYYYY-yyyyy'");
        }
    }
     
    class Zoopark
    {
        static List<IAnimal> animals = new List<IAnimal>();
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Что вы хотите сделать");
                Console.WriteLine("1 - Добавить льва");
                Console.WriteLine("2 - Добавить слона");
                Console.WriteLine("3 - Покормить");
                Console.WriteLine("4 - Список животных");
                Console.WriteLine("5 - Погладить");
                Console.WriteLine("6 - Выход");

                int choise;
                if (!int.TryParse(Console.ReadLine(), out choise))
                {
                    Console.WriteLine("Ошибка: нужно ввести число!");
                    continue;
                }

                if (choise > 6 || choise < 1)
                {
                    Console.WriteLine("Нету таких функций");
                    continue;
                }

                switch (choise)
                {
                    case 1:
                        AddLion();
                        break;;
                    case 2:
                        AddElephant();
                        break;
                    case 3:
                        FeedAnimal();  
                        break;
                    case 4:
                        ListAnimals();
                        break;
                    case 5:
                        StrokeAnimal();
                        break;
                     case 6:
                        End();
                        return;
                    default:
                        Console.WriteLine("Ты как-то сломал программу");
                        break;
                }
            }
        }

        static void AddLion()
        {
            Console.Write("Введите имя льва: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrEmpty(name) )
            {
                Console.WriteLine("Имя не может быть пустым!");
                return;
            }

            Console.Write("Введите энергию льва: ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int energy))
            {
                Console.WriteLine("Ошибка: нужно ввести число!");
                return;
            }
            if(energy<0)
            {
                System.Console.WriteLine("Энергия не может быть отрцательной");
                return;
            }

            IAnimal lion = new Lion(name, energy);
            animals.Add(lion);
            Console.WriteLine($"Лев или Львица {name} добавлен(а) с энергией {energy}!");
        }
        static void AddElephant()
        {
            Console.Write("Введите имя слона: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Имя не может быть пустым!");
                return;
            }

            Console.Write("Введите энергию слона: ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int energy))
            {
                Console.WriteLine("Ошибка: нужно ввести число!");
                return;
            }

            IAnimal elephant  = new Elephant(name, energy);
            animals.Add(elephant);
            Console.WriteLine($"Слон {name} добавлен(а) с энергией {energy}!");
        }

        static void FeedAnimal()
        {
            if (animals.Count == 0)
            {
                Console.WriteLine("Нет животных для кормления!");
                return;
            }

            Console.WriteLine("Введите имя животного для кормления:");
            string? name = Console.ReadLine();
            IAnimal? animal = animals.Find(a => a.Name == name);
            if (animal != null)
            {
                animal.Feed();
            }
            else
            {
                Console.WriteLine("Животное с таким именем не найдено.");
            }
        }

        static void ListAnimals()
        {
            Console.WriteLine("Список животных:");
            foreach (IAnimal animal in animals)
            {
                if(animal is Lion){
                Console.WriteLine($"Лев {animal.Name} — энергия {animal.Energy}");
                }
                else if(animal is Elephant)
                {
                    Console.WriteLine($"Слон {animal.Name} — энергия {animal.Energy}");
                }
                else
                {
                    System.Console.WriteLine("НЕТУ ТАКОГО ЖИВОТНОГО");
                    return;
                }
            }
        }

        static void StrokeAnimal()
        {
             System.Console.WriteLine("Список животных");
             foreach (IAnimal ip in animals)
            {
                 if(ip is Lion)
                {
                Console.WriteLine($"Лев: {ip.Name}");
                }
                else if(ip is Elephant)
                {
                    Console.WriteLine($"Слон: {ip.Name}");
                }
                else
                {
                    System.Console.WriteLine("Нету животного с этим именем");
                    return;
                }
            }
            if (animals.Count == 0)
            {
                Console.WriteLine("Нет животных чтобы погладить!");
                return;
            }

            Console.WriteLine("Введите имя животного:");
            string? name = Console.ReadLine();
            IAnimal? animal = animals.Find(a => a.Name == name);
            if (animal != null)
            {
                animal.Stroke();
            }
            else
            {
                Console.WriteLine("Животное с таким именем не найдено.");
                return;
            }
        }

        static void End()
        {
            Console.WriteLine("Завершение работы");
        }
    }
}
