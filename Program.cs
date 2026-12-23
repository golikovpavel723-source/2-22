//Console.WriteLine("It's easy to win forgiveness for being wrong;");
//Console.WriteLine("    being right is what gets you into real trouble.");
//Console.WriteLine("Bjarne Stroustrup");



//double sum = 0;
//double prod = 1;
//double min = 0;
//double max = 0;

//for (int i = 0; i < 5; i++)
//{
//    double num = double.Parse(Console.ReadLine());
//    sum += num;
//    prod *= num;
//    if (i == 0 || num < min) min = num;
//    if (i == 0 || num > max) max = num;
//}

//Console.WriteLine($"Сума: {sum}");
//Console.WriteLine($"Добуток: {prod}");
//Console.WriteLine($"Мінімум: {min}");
//Console.WriteLine($"Максимум: {max}");





//int n = int.Parse(Console.ReadLine());
//int rev = 0;

//while (n > 0)
//{
//    rev = rev * 10 + n % 10;
//    n /= 10;
//}

//Console.WriteLine(rev);



//int start = int.Parse(Console.ReadLine());
//int end = int.Parse(Console.ReadLine());

//int a = 0;
//int b = 1;

//while (a <= end)
//{
//    if (a >= start)
//    {
//        Console.Write(a + " ");
//    }
//    int next = a + b;
//    a = b;
//    b = next;
//}




//int a = int.Parse(Console.ReadLine());
//int b = int.Parse(Console.ReadLine());

//for (int i = a; i <= b; i++)
//{
//    for (int j = 0; j < i; j++)
//    {
//        Console.Write(i + " ");
//    }
//    Console.WriteLine();
//}





//Console.Write("Довжина: ");
//int length = int.Parse(Console.ReadLine());

//Console.Write("Символ: ");
//char symbol = Console.ReadLine()[0];

//Console.Write("Напрямок (1 - горизонтальна, 2 - вертикальна): ");
//int dir = int.Parse(Console.ReadLine());

//for (int i = 0; i < length; i++)
//{
//    if (dir == 1)
//        Console.Write(symbol);
//    else
//        Console.WriteLine(symbol);
//}





//int n = int.Parse(Console.ReadLine());

//for (int i = 1; i <= n; i++)
//{
//    int num = i;
//    int rev = 0;

//    while (num > 0)
//    {
//        rev = rev * 10 + num % 10;
//        num /= 10;
//    }

//    if (i == rev)
//    {
//        Console.Write(i + " ");
//    }
//}




//int n = int.Parse(Console.ReadLine());

//for (int i = 1; i <= n; i++)
//{
//    for (int j = 1; j <= i; j++)
//    {
//        Console.Write(j + " ");
//    }
//    Console.WriteLine();
//}