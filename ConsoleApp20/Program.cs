//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using ConsoleApp20.Models;
Student student = new Student(10, 50, 5000, 100);
while (student)
{
    Console.WriteLine("Статус студента:");
    Console.WriteLine($"Щастя: {student.Happiness}/10");
    Console.WriteLine($"Ситість: {student.Satiety}/100");
    Console.WriteLine($"Гроші: {student.Money} грн");
    Console.WriteLine($"Середній бал: {student.AverageGrade}");
    Console.WriteLine("Оберіть дію:");
    Console.WriteLine("1 - Навчання");
    Console.WriteLine("2 - Їсти сендвіч");
    Console.WriteLine("3 - Робота");
    Console.WriteLine("4 - Грати в CS2");
    Console.WriteLine("5 - Прогулянка");
    Console.WriteLine("6 - Прибирання");
    Console.WriteLine("7 - Відкрити кейс в CS2");
    Console.WriteLine("8 - Ставка на футбол");
    Console.WriteLine("0 - Вихід");
    string input = Console.ReadLine();
    switch (input)
    {
        case "1":
            Console.Write("Скільки пар сьогодні? ");
            int par = int.Parse(Console.ReadLine());
            student.Study(par);
            break;
        case "2":
            Console.Write("Вага сендвіча: ");
            int weight = int.Parse(Console.ReadLine());
            Sandwich sandwich = new Sandwich { Weight = weight };
            student.Eat(sandwich);
            break;
        case "3":
            student.Work();
            break;
        case "4":
            student.GameCS2();
            break;
        case "5":
            student.Gylatu();
            break;
        case "6":
            student.CleanHouse();
            break;
        case "7":
            student.OpenCaseInCS2();
            break;
        case "8":
            student.StavkuNaFutbool();
            break;
        case "0":
            Console.WriteLine("До зустрічі!");
            return;
        default:
            Console.WriteLine("Невідома дія.");
            break;
    }
    Console.WriteLine("-----------------------------");
}
Console.WriteLine("Студент більше не витримав. Гра завершена.");