using System;

class Program
{
    static void Main()
    {
        Console.Write("Minimum değeri girin: ");
        int min = int.Parse(Console.ReadLine());

        Console.Write("Maksimum değeri girin: ");
        int max = int.Parse(Console.ReadLine());

        int[] sayilar = SayiUret(min, max);

        Console.WriteLine("\nOluşturulan Dizi:");
        DiziYazdir(sayilar);

        int enBuyuk = EnBuyukDeger(sayilar);
        int enKucuk = EnKucukDeger(sayilar);

        Console.WriteLine($"\nEn Büyük Değer: {enBuyuk}");
        Console.WriteLine($"En Küçük Değer: {enKucuk}");
    }

    
    static int[] SayiUret(int min, int max)
    {
        Random rnd = new Random();
        int[] dizi = new int[10];

        for (int i = 0; i < dizi.Length; i++)
        {
            dizi[i] = rnd.Next(min, max + 1); 
        }

        return dizi;
    }

    
    static void DiziYazdir(int[] dizi)
    {
        foreach (int sayi in dizi)
        {
            Console.Write(sayi + " ");
        }
        Console.WriteLine();
    }

    
    static int EnBuyukDeger(int[] dizi)
    {
        int enBuyuk = dizi[0];
        foreach (int sayi in dizi)
        {
            if (sayi > enBuyuk)
                enBuyuk = sayi;
        }
        return enBuyuk;
    }

    
    static int EnKucukDeger(int[] dizi)
    {
        int enKucuk = dizi[0];
        foreach (int sayi in dizi)
        {
            if (sayi < enKucuk)
                enKucuk = sayi;
        }
        return enKucuk;
    }
}
