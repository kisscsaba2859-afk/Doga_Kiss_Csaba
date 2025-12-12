using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlati_munka_KCs
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Szia! Kérlek add meg egy autó adatait: ");
            Console.Write("Márka: ");
            string marka = Console.ReadLine();
            Console.Write("Típus: ");
            string tipus = Console.ReadLine();
            Console.Write("Gyárási év: ");
            int gyar_ev = int.Parse(Console.ReadLine());
            Console.Write("Üzemanyag fogyasztás: ");
            double uzema_fogyasztas = double.Parse(Console.ReadLine());
            Console.Write("Megtett kilométerek száma: ");
            int megtett_km_szama = int.Parse(Console.ReadLine());

            var egyAuto = new Auto(marka, tipus, gyar_ev, uzema_fogyasztas, megtett_km_szama);
            egyAuto.Adatkiiras();

            Console.ReadKey();
        }
    }
}
