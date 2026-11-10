
//1 . 

//Console.Write("Məhsulun qiymətini daxil edin: ");
//decimal qiymet = decimal.Parse(Console.ReadLine());

//Console.Write("Alıcının verdiyi pulu daxil edin: ");
//decimal pul = decimal.Parse(Console.ReadLine());

//if (pul >= qiymet)
//{
//    Console.WriteLine($"Qaytarılacaq məbləğ: {pul - qiymet:F2} manat");
//}
//else
//{
//    Console.WriteLine($"Çatışmayan məbləğ: {qiymet - pul:F2} manat");
//}



//2 .

//Console.Write("Yaşınızı daxil edin: ");
//int yas = int.Parse(Console.ReadLine());

//if (yas < 12)
//{
//    Console.WriteLine("Biletin qiyməti 5 manatdır.");
//}
//else
//{
//    Console.WriteLine("Biletin qiyməti 8 manatdır.");
//}


//3 .
//Console.Write("İmtahan balını daxil edin (0–100): ");
//int bal = int.Parse(Console.ReadLine());

//if (bal > 100 || bal < 0)
//{
//    Console.WriteLine("Bal 0 ilə 100 arasında olmalıdır.");
//}
//else if (bal >= 51)
//{
//    Console.WriteLine("Keçdi");
//}
//else
//{
//    Console.WriteLine("Kəsildi");
//}

//4 .


//Console.Write("Sifarişin məbləğini daxil edin: ");
//decimal mebleg = decimal.Parse(Console.ReadLine());

//if (mebleg < 50)
//{
//    mebleg += 5;
//}

//Console.WriteLine($"Yekun məbləğ: {mebleg:F2} manat");

//5 .


//Console.Write("Tam ədəd daxil edin: ");
//int eded = int.Parse(Console.ReadLine());

//if (eded > 0)
//{
//    Console.WriteLine("Müsbət");
//}
//else if (eded < 0)
//{
//    Console.WriteLine("Mənfi");
//}
//else
//{
//    Console.WriteLine("Sıfır");
//}

//6 .


//Console.Write("Müsbət tam ədəd daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//for (long i = 1; i <= n; i++)
//{
//    Console.WriteLine(i);
//}


//7 .


//Console.Write("Müsbət tam ədəd daxil edin: ");
//int n = int.Parse(Console.ReadLine());
//int cem = 0;

//for (int i = 1; i <= n; i++)
//{
//    cem += i;
//}

//Console.WriteLine($"Ədədlərin cəmi: {cem}");

//8 .


//Console.Write("Tam ədəd daxil edin: ");
//int eded = int.Parse(Console.ReadLine());

//for (int i = 1; i <= 10; i++)
//{
//    int cavab = (int)eded * i;
//    Console.WriteLine($"{eded} × {i} = {cavab}");
//}

//9 .


//int cem = 0;

//for (int gun = 1; gun <= 7; gun++)
//{
//    Console.Write($"{gun}-ci gün oxunan səhifə sayı: ");
//    int sehife = int.Parse(Console.ReadLine());
//    cem += sehife;
//}

//Console.WriteLine($"Həftə ərzində oxunan səhifələrin sayı: {cem}");

//10 .


//Console.Write("Müsbət tam ədəd daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//for (int i = n; i >= 1; i--)
//{
//    Console.WriteLine(i);
//}

//11 .

//Console.Write("Tələbə sayını daxil edin: ");
//int telebeSayi = int.Parse(Console.ReadLine());

//int kecen = 0;
//int kesilen = 0;

//for (int i = 1; i <= telebeSayi; i++)
//{
//    Console.Write($"{i}-ci tələbənin balını daxil edin: ");
//    int bal = int.Parse(Console.ReadLine());

//    if (bal >= 51)
//    {
//        kecen++;
//    }
//    else
//    {
//        kesilen++;
//    }
//}

//Console.WriteLine($"Keçən tələbələrin sayı: {kecen}");
//Console.WriteLine($"Kəsilən tələbələrin sayı: {kesilen}");


//12 .


//Console.Write("Neçə ədəd daxil edəcəksiniz? ");
//int n = int.Parse(Console.ReadLine());
//long cem = 0;

//for (int i = 1; i <= n; i++)
//{
//    Console.Write($"{i} nömrəli ədədi daxil edin: ");
//    int eded = int.Parse(Console.ReadLine());

//    if (eded > 0)
//    {
//        cem += eded;
//    }
//}

//Console.WriteLine($"Müsbət ədədlərin cəmi: {cem}");