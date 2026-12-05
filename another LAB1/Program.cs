Console.Write("Порядковый номер n: ");
    int n = int.Parse(Console.ReadLine());
int stolb = 5;
int strok = 10;

int numb = (n - 1) / stolb + 1;
int stol = (n - 1) % stolb + 1;

int numb2 = (n - 1) % strok + 1;
int stol2 = (n - 1) / strok + 1;

Console.WriteLine("Часть 1 (построчно):");
Console.WriteLine("строка номер: " + numb);
Console.WriteLine("столбик номер: " + stol);

Console.WriteLine("часть 2 (по столбцам):");
Console.WriteLine("");
Console.WriteLine("строка номер: " + numb2);
Console.WriteLine("столбик номер: " + stol2);
