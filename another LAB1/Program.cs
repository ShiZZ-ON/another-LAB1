Console.Write("Порядковый номер n: ");
    int n = int.Parse(Console.ReadLine());
int stolb = 5;
int numb = (n - 1) / stolb + 1;
int stol = (n - 1) % stolb + 1;

Console.WriteLine("строка номер: " + numb);
Console.WriteLine("столбик номер: " + stol);