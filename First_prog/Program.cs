//Подстановка значения переменной в строку
/*int age = 33; // целое число
string name = "Игорь"; //текст

Console.WriteLine("Hello, World!");
Console.WriteLine($"Имя: {name}, возраст: {age}");
*/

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
