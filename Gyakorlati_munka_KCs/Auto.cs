using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlati_munka_KCs
{
    class Auto
    {
        public Auto(string marka, string tipus, int gyar_ev, double uzema_fogyasztas, int megtett_km_szama)
        {
            Marka = marka;
            Tipus = tipus;
            Gyar_ev = gyar_ev;
            Uzema_fogyasztas = uzema_fogyasztas;
            Megtett_km_szama = megtett_km_szama;
        }

        public string Marka { get; set; }
        public string Tipus { get; set; }
        public int Gyar_ev { get; set; }
        public double Uzema_fogyasztas { get; set; }
        public int Megtett_km_szama { get; set; }

        public int Eletkor()
        {
            return DateTime.Now.Year - Gyar_ev;
        }
        public double Uzemanyag_felhasznalas()
        {
            return (Megtett_km_szama/100) / Uzema_fogyasztas;
        }
        public double Atlagfogyasztas_kmre()
        {
            return (double)Uzema_fogyasztas / 100;
        }
        public void Adatkiiras()
        {
            
            Console.WriteLine($"Márka: {Marka}");
            Console.WriteLine($"Típus: {Tipus}");
            Console.WriteLine($"Gyártási év: {Gyar_ev}");
            Console.WriteLine($"Életkor: {Eletkor()} év");
            Console.WriteLine($"Fogyasztás: {Uzema_fogyasztas}l/100km");
            Console.WriteLine($"Megtett kilométer: {Megtett_km_szama} km");
            Console.WriteLine($"Összesen felhasznált üzemanyag: {Math.Round(Uzemanyag_felhasznalas(),2)} liter");
            Console.WriteLine($"Átlagos fogyasztás 1 km-re: {Atlagfogyasztas_kmre()} liter/km");
        }
    }
}
