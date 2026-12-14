
lesson2.HMath _clsmatch = new lesson2.HMath();

Console.WriteLine("Вводим количество элементов");
var count = int.Parse(Console.ReadLine()!);
var array=new int[count];

for (var i = 0; i < array.Length; i++)
{
Console.WriteLine($"Введите числа{i + 1}");
var elm = int.Parse(Console.ReadLine()!);
array[i] = elm;
}
Console.WriteLine("Ваш массив:");

foreach (var elm in array)
{
    Console.Write(elm + " ");
}

Console.WriteLine("Результат Факториала");
Console.WriteLine(_clsmatch.factorial(5));

Console.WriteLine("Результат Макс");
Console.WriteLine(_clsmatch.Max(new int[] { 5, 6, 7, 8 }));

Console.WriteLine("Результат Мин");
Console.WriteLine(_clsmatch.Min(new int[] { 5, 6, 7, 8 }));

Console.WriteLine("Результат Сумм");
Console.WriteLine(_clsmatch.Sum(new int[] { 5, 6, 7, 8 }));
