using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int hasil;
            calculator calculator = new calculator();
            hasil = calculator.Penjumlahan(10, 2);
            calculator.CetakHasil(hasil);

            hasil = calculator.Penjumlahan(10, 2 , 3);
            calculator.CetakHasil(hasil);

            hasil = calculator.Pengurangan(7, 2);
            calculator.CetakHasil(hasil);

            hasil = calculator.Perkalian(5, 2);
            calculator.CetakHasil(hasil);

            Console.ReadKey();
        }
    }
}
