// 1 .

//Console.Write("Neçə ədəd daxil edəcəksən? ");
//int n = int.Parse(Console.ReadLine());

//if (n <= 0)
//{
//    Console.WriteLine("Ədədlərin sayı müsbət olmalıdır.");
//    return;
//}

//Console.Write("1-ci ədədi daxil et: ");
//int enBoyuk = int.Parse(Console.ReadLine());

//for (int i = 2; i <= n; i++)
//{
//    Console.Write($"{i} nömrəli ədədi daxil et: ");
//    int eded = int.Parse(Console.ReadLine());

//    if (eded > enBoyuk)
//    {
//        enBoyuk = eded;
//    }
//}

//Console.WriteLine($"Ən böyük ədəd: {enBoyuk}");

// 2 .

//long cem = 0;
//int say = 0;

//while (cem < 100)
//{
//    Console.Write("Müsbət tam ədəd daxil et: ");
//    int eded = int.Parse(Console.ReadLine());

//    if (eded <= 0)
//    {
//        Console.WriteLine("Ədəd sıfırdan böyük olmalıdır.");
//        continue;
//    }

//    cem += eded;
//    say++;
//}

//Console.WriteLine($"Yekun cəm: {cem}");
//Console.WriteLine($"Qəbul edilən ədədlərin sayı: {say}");


// 3 .

//for (int cehd = 1; cehd <= 3; cehd++)
//{
//    Console.Write($"{cehd}-ci cəhd. Şifrəni daxil et: ");

//    if (Console.ReadLine() == "Code123")
//    {
//        Console.WriteLine("Giriş uğurludur");
//        return;
//    }
//}

//Console.WriteLine("Giriş bloklandı");


// 4 .

//Console.Write("Müsbət tam ədəd daxil et: ");
//int eded = int.Parse(Console.ReadLine());

//if (eded <= 0)
//{
//    Console.WriteLine("Ədəd sıfırdan böyük olmalıdır.");
//    return;
//}

//int ters = 0;

//while (eded > 0)
//{
//    int reqem = eded % 10;
//    ters = ters * 10 + reqem;
//    eded = eded / 10;
//}

//Console.WriteLine($"Tərsinə çevrilmiş ədəd: {ters}");


// 5 .

//Console.Write("Neçə Fibonacci ədədi göstərilsin? ");
//int n = int.Parse(Console.ReadLine());

//long a = 0;
//long b = 1;
//long c;

//for (int i = 1; i <= n; i++)
//{
//    Console.WriteLine(a);

//    c = a + b;
//    a = b;
//    b = c;
//}









