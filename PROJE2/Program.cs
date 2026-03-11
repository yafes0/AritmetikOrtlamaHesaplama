using System.Security.Cryptography.X509Certificates;

namespace PROJE2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double SAYI1;
            double SAYI2;
            string METİN1;
            string METİN2;
            
            double SONUÇ;

            Console.WriteLine("lütfen 1.sayıyı giriniz:");
            METİN1 = Console.ReadLine();
            SAYI1 = Convert.ToDouble(METİN1);

            Console.WriteLine("lütfen 2.sayıyı giriniz:");
            METİN2 = Console.ReadLine();
            SAYI2 = Convert.ToDouble(METİN2);

            SONUÇ = (SAYI1 + SAYI2) / 2d;

            Console.WriteLine("{0} sayısı ile {1} sayısının aritmetik ortalaması {2} olur", SAYI1, SAYI2,SONUÇ); 









        }
    }
}
