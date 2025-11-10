
Console.Write("Введите первое число от 1 до 180: ");
double y = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число от 1 до 180: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите двузначное число: ");
double c = Convert.ToDouble(Console.ReadLine());

double t;
t = y / 2;
double z = Math.Round(t, 0);

double k;
k = x + c;
double l = Math.Round(k, 0);


if (y > 0 & y < 181 & x > 0 & x < 181 & c > 0 & c < 100 & l > 0 & l < 100)
{
    Console.WriteLine($"1: {z}. 2: {l}.");
}
else
{
    Console.WriteLine($"Извините, вы не то ввели.");
}