Console.WriteLine("калькулятор ИМТ");
Console.Write("введите вес (кг): ");
double weight = double.Parse(Console.ReadLine());
Console.Write("введите рост (м, 1,75): ");
double height = double.Parse(Console.ReadLine());
double bmi = weight / Math.Pow(height, 2);
string category;
if (bmi < 18.5)
{
    category = "недостаточный вес";
}
else if (bmi < 25)
{
    category = "нормальный вес";
}
else if (bmi < 30)
{
    category = "избыточный вес";
}
else
{
    category = "ожирение..";
}
Console.WriteLine($"Ваш ИМТ: {Math.Round(bmi, 2)}");
Console.WriteLine($"Категория: {category}");
