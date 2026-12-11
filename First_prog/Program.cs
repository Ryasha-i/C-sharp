/*
//Подстановка значения переменной в строку
int age = 33; // целое число
string name = "Игорь"; //текст

Console.WriteLine("Hello, World!");
Console.WriteLine($"Имя: {name}, возраст: {age}");
*/

/*
//Условный оператор if/else
int temp;

Console.Write("Введите текущую температуру: ");
temp = Convert.ToInt32(Console.ReadLine());

if (temp > 25)
{
    Console.WriteLine("Жарко");
}
else if (temp > 15)
{
    Console.WriteLine("Комфортно");
}
else
{
    Console.WriteLine("Холодно");
}
*/

/*
// Циклы

//for
using System.Diagnostics.Metrics;

for (int i = 5; i >= 0; i--)
{
    Console.WriteLine($"Итерация номер {i}");
}

//while
int counter = 0;
while (counter < 3)
{
    Console.WriteLine($"Счетчик: {counter}");
    counter++;
}
*/

for (int i = 1; i < 11; i++)
{
    if (i % 2 != 0)
    {
        Console.WriteLine($"Результат умножения: {i * 7}");
    } 
    else
    {
        Console.WriteLine($"Результат умножения: {2 * 7}");
    }
}
