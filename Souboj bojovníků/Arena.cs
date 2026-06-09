using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Souboj_bojovníků
{
    internal class Arena
    {
        public int ZobrazMenu()
        {
            int volba;

            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("          ENERGY DUEL");
            Console.WriteLine("=================================");
            Console.WriteLine();
            Console.WriteLine("1 - Spustit hru");
            Console.WriteLine("2 - Konec");

            while (!int.TryParse(Console.ReadLine(), out volba) ||
                   volba < 1 || volba > 2)
        
            {
                Console.WriteLine("Neplatná volba!");
            }

            return volba;
        }

        public void ZobrazStav(Player hrac, Player pocitac)
        {
            Console.WriteLine("\n--- STAV HRY ---");

            Console.WriteLine($"{hrac.Jmeno} | Životy: {hrac.Zivoty} | Energie: {hrac.Energie}");
            Console.WriteLine($"{pocitac.Jmeno} | Životy: {pocitac.Zivoty} | Energie: {pocitac.Energie}");
            Console.WriteLine();
        }

        public void Zprava(string text)
        {
            Console.WriteLine(text);
        }
        public bool ChcesHratZnovu()
        {
            int volba;

            Console.WriteLine();
            Console.WriteLine("1 - Hrát znovu");
            Console.WriteLine("2 - Ukončit");

            while (!int.TryParse(Console.ReadLine(), out volba) ||
                   volba < 1 || volba > 2)
            {
                Console.WriteLine("Neplatná volba!");
            }

            return volba == 1;
        }
    }
}
