using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp20.Models
{
    public class Student
    {
        int happiness;
        int satiety;
        int money;
        double averageGrade;

        public int Happiness
        {
            get => happiness;
            set
            {
                if (value < 0 || value > 10)
                {
                    Console.WriteLine("Error: Happiness must be between 0 and 10");
                }
                else
                {
                    happiness = value;
                }
            }
        }
        public int Satiety
        {
            get => satiety;
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Error: Satiety must be between 0 and 100");
                }
                else
                {
                    satiety = value;
                }
            }
        }
        public int Money
        {
            get => money;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Money cannot be negative");
                }
                else
                {
                    money = value;
                }
            }
        }
        public double AverageGrade
        {
            get => averageGrade;
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Error: Grade must be between 0 and 100");
                }
                else
                {
                    averageGrade = value;
                }
            }
        }
        public Student(int happiness, int satiety, int money, double averageGrade)
        {
            Happiness = happiness;
            Satiety = satiety;
            Money = money;
            AverageGrade = averageGrade;
        }
        public void Study(int par)
        {
            Console.Write("Write count par today");

            if (par == 0)
            {
                happiness += 1;
                Console.WriteLine("Сьогодні повезло))))");
            }
            else if (par > 0 && par <= 2)
            {
                happiness -= 1;
                satiety -= 5;
                averageGrade += 5;
                Console.WriteLine("Нормальний день, можна ввечері і в кс піти)))");
            }
            else if (par > 2 && par <= 4)
            {
                happiness -= 2;
                satiety -= 10;
                averageGrade += 10;
                Console.WriteLine("Важкий день, ну походу без кс сьогодні, ну але клуб вночі нічого точно треба іти");
            }
            else if (par > 4 || par < 8)
            {
                happiness -= 3;
                satiety -= 15;
                averageGrade += 15;
                Console.WriteLine("Жесть, як важко, ну походу сьогодні без кс і без клубу");
            }
            else
            {
                Console.WriteLine("Error: Напиши нормально");
            }

        }
        public void Eat(Sandwich sandwich)
        {
            if (sandwich.Weight > 0 || sandwich.Weight < 100)
            {
                satiety += sandwich.Weight / 30;
            }
            else if (sandwich.Weight > 100 || sandwich.Weight < 300)
            {
                satiety += sandwich.Weight / 20;
            }
            else if (sandwich.Weight > 300 || sandwich.Weight < 500)
            {
                satiety += sandwich.Weight / 10;
            }
            else if (sandwich.Weight > 500)
            {
                satiety += sandwich.Weight / 5;
            }
            else
            {
                Console.WriteLine("Error: Напиши нормально");
            }
        }
        public void Work()
        {
            Console.Write("Write count hours today");
            int hours = Convert.ToInt32(Console.ReadLine());
            {
                if (hours > 0 && hours <= 4)
                {
                    happiness -= 1;
                    satiety -= 5;
                    money += 50;
                    Console.WriteLine("Гроші заробив, молодець))))");
                }
                else if (hours > 4 && hours <= 8)
                {
                    happiness -= 2;
                    satiety -= 10;
                    money += 100;
                    Console.WriteLine("Ну хороший робочий день, на клуб вночі стане");
                }
                else if (hours > 8 || hours < 12)
                {
                    happiness -= 3;
                    satiety -= 15;
                    money += 150;
                    Console.WriteLine("фуххх, ну сьогодні грошей багато заробив");
                }
                else
                {
                    Console.WriteLine("Error: Напиши нормально");
                }
            }
        }
        public void GameCS2()
        {
            Console.Write("Write count hours today");
            int hours = Convert.ToInt32(Console.ReadLine());
            if (hours > 0 && hours <= 2)
            {
                happiness += 2;
                satiety -= 5;
                Console.WriteLine("Круто пограли, можна іще");
            }
            else if (hours > 2 && hours <= 4)
            {
                happiness += 5;
                satiety -= 10;
                Console.WriteLine("Круто пограли, але треба і вчитись трохи");
            }
            else if (hours > 4 || hours < 6)
            {
                happiness += 10;
                satiety -= 15;
                Console.WriteLine("Вау, круто пограли, але завтра на пари не зможу піти");
            }
            else
            {
                Console.WriteLine("Error: Напиши нормально");
            }
        }
        public void Gylatu()
        {
            Console.Write("Write count hours today");
            int hours = Convert.ToInt32(Console.ReadLine());
            if (hours > 0 && hours <= 2)
            {
                happiness += 3;
                satiety -= 5;
                money -= 10;
                Console.WriteLine("Круто погуляли, можна іще");
            }
            else if (hours > 2 && hours <= 4)
            {
                happiness += 7;
                satiety -= 10;
                money -= 20;
                Console.WriteLine("Круто погуляли, але треба і вчитись трохи");
            }
            else if (hours > 4 || hours < 6)
            {
                happiness += 10;
                satiety -= 15;
                money -= 50;
                Console.WriteLine("Вау, круто погуляли, але завтра на пари не зможу піти");
            }
            else
            {
                Console.WriteLine("Error: Напиши нормально");
            }
        }
        public void CleanHouse()
        {
            Console.Write("Write count hours today");
            int hours = Convert.ToInt32(Console.ReadLine());
            if (hours > 0 && hours <= 2)
            {
                happiness -= 1;
                satiety -= 5;
                Console.WriteLine("Ну прибрався, тепер можна і вчитись");
            }
            else if (hours > 2 && hours <= 4)
            {
                happiness -= 2;
                satiety -= 10;
                Console.WriteLine("Ну прибрався, тепер можна і вчитись, але треба відпочити");
            }
            else if (hours > 4 || hours < 6)
            {
                happiness -= 3;
                satiety -= 15;
                Console.WriteLine("Фуххх, ну прибрався, тепер можна і вчитись, але треба відпочити і поспати");
            }
            else
            {
                Console.WriteLine("Error: Напиши нормально");
            }
        }
        public void OpenCaseInCS2()
        {
            Random rnd = new Random();
            int chance = rnd.Next(0, 100);

            if (chance < 20)
            {
                int prize = rnd.Next(100, 501);
                money += prize;
                Console.WriteLine($"Найс. з кейса випав норм скін і ти продав його за {prize} грн.");
            }
            else
            {
                int loss = 20;
                money -= loss;
                Console.WriteLine($"Жах, знову Габен не дав скін ти програв {loss} грн.");
            }

        }
        public void StavkuNaFutbool()
        {
            Console.Write("Write suma stavku");
            int suma = Convert.ToInt32(Console.ReadLine());
            if (suma > 100)
            {
                Console.WriteLine("Error: Ставка не може бути більше 100 грн");
                return;
            }
            Random rnd = new Random();
            int chance = rnd.Next(0, 100);
            if (chance < 20)
            {
                int prize = rnd.Next(suma, 2000);
                money += prize;
                Console.WriteLine($"Ти виграв ставку на футболі і отримав {prize} грн.");
            }
            else
            {
                int loss = suma;
                money -= loss;
                Console.WriteLine($"Знову става не зайшла, ну нт {loss} грн.");
            }
        }
        public static bool operator true(Student student)
        {
            return student.Happiness > 0 &&
                   student.Satiety >= 0 &&
                   student.Money >= 0 &&
                   student.AverageGrade >= 0;
        }
        public static bool operator false(Student student)
        {
            return student.Happiness <= 0 ||
                   student.Satiety < 0 ||
                   student.Money < 0 ||
                   student.AverageGrade < 0;
        }




    }
}