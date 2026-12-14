
lesson2.HMath _clsmatch = new lesson2.HMath();

Console.WriteLine("Вводим количество элементов");
var count=int.Parse(Console.ReadLine());
var array=new int[count];

for (var i = 0; i < array.Length; i++)
{
Console.WriteLine($"Введите числа{i + 1}");
var elm = int.Parse(Console.ReadLine());
array[i] = elm;
}
Console.WriteLine("Ваш массив:");

foreach (var elm in array)
{
    Console.Write(elm + " ");
}
Console.WriteLine();
Console.WriteLine("Результат Факториала");
Console.WriteLine(_clsmatch.factorial(5));

Console.WriteLine("Результат Макс");
Console.WriteLine(_clsmatch.Max(array));

Console.WriteLine("Результат Мин");
Console.WriteLine(_clsmatch.Min(array));

Console.WriteLine("Результат Сумм");
Console.WriteLine(_clsmatch.Sum(array));
