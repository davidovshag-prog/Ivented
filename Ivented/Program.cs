using Ivented;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Привіт козаки!");

void DisplayAutoInfo(string info) // Дисплей атомобіля
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(info);
    Console.ResetColor();
}

void DisplayAutoProblem(string problem)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"!!! ПОПЕРЕДЖЕННЯ: {problem} !!!");
    Console.ResetColor();
}


//Створюємо об'єкт автомобіля
Car car = new Car("BMW", 240);

car.DisplayInfoEvent += DisplayAutoInfo;
car.ProblemEvent += DisplayAutoProblem;

Console.WriteLine("\n--- Тест 1: Перевищення швидкості ---");
car.Run(241);

Console.WriteLine("\n--- Тест 2: Гальмування і нормальна їзда ---");
car.Run(-200);
car.Run(150); 

Console.WriteLine("\n--- Тест 3: Зупинка ---");
car.Run(-200);