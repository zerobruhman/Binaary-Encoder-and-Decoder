using System;
using System.Text;

class Program
{
    static int BinerkeDesimal(int n)
    {
        int hasil = 0;
        char[] charn = n.ToString().ToCharArray();

        for (int i = 0; i < charn.Length; i++)
        {
            if (charn[i] != '0' && charn[i] != '1')
            {
                Console.WriteLine("Input bukan bilangan biner!");
                return -1;
            }

            int digit = charn[charn.Length - i - 1] - '0'; //ubah ke bilangan bulat
            Console.WriteLine(hasil + " + " + digit + " * " + (1 << i));
            hasil += digit * (1 << i); //2^i
        }

        return hasil;
    }
    static string DesimalkeBiner(int n)
    {
        if (n == 0) return "0";

        StringBuilder biner = new StringBuilder();

        while (n > 0)
        {
            int sisa = n % 2;
            biner.Insert(0, sisa);
            n /= 2;
        }
        return biner.ToString();
    }
    static void Main(string[] args)
    {
        int biner = 1011;
        int desimal = BinerkeDesimal(biner);

        if (desimal != -1)
            Console.WriteLine($"Desimal dari {biner} adalah: {desimal}");

        Console.WriteLine(DesimalkeBiner(11));
    }
}
