using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. sayı işlemi 
            Console.WriteLine("Lütfen 1. Sayıyı Giriniz");
            double sayi1=Convert.ToDouble(Console.ReadLine());
            // 3. İkinci girilen İşlem
            Console.WriteLine("Lütfen 2. Sayıyı Giriniz:");
            double sayi2 = Convert.ToDouble(Console.ReadLine());

            // 2. Seçilen İşlem
            Console.WriteLine("Lütfen Yapmak istedğiniz İşlemi Seçiniz(+,-,*,/):");
            char isaret=Convert.ToChar(Console.ReadLine());

            switch (isaret)
            {
                case '+':
                    Console.WriteLine($"Sonuc:{sayi1 + sayi2}");
                break;
                case '-':
                    Console.WriteLine($"Sonuc:{sayi1 - sayi2}");
                break;
                case '*':
                    Console.WriteLine($"Sonuc:{sayi1 * sayi2}");
                break;
                case '/':
                    if (sayi2 !=0)
                    Console.WriteLine($"Sonuc:{sayi1 / sayi2}");
                    else
                        Console.WriteLine("Sayı 0 bölünemez");
                break;

            }
          
            



        }
    }
}
