using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Souboj_bojovníků
{
    internal class Hra
    {

        private Player hrac;
        private Player pocitac;
        private Arena arena;
        private Random random = new Random();

        public Hra(Player hrac, Player pocitac, Arena arena)
        {
            this.hrac = hrac;
            this.pocitac = pocitac;
            this.arena = arena;
        }

        public void Spustit()
        {
            while (hrac.JeNazivu() && pocitac.JeNazivu())
            {
                arena.ZobrazStav(hrac, pocitac);

                int akceHrace = VyberAkci();
                int akcePc = VyberAkciPc();

                VyhodnotKolo(akceHrace, akcePc);

                Console.WriteLine("\nStiskni klávesu pro další kolo...");
                Console.ReadKey();
                Console.Clear();
            }

            if (hrac.JeNazivu())
                arena.Zprava("Vyhrál jsi!");
            else
                arena.Zprava("Prohrál jsi!");
        }
        // tady jsem použil AI
        private int VyberAkciPc()
        {
            if (pocitac.Energie == 0)
            {
                return 1; // nabití
            }

            

            int nahoda = random.Next(1, 101);

            if (nahoda <= 50)
            {
                return 2; // útok
            }

            if (nahoda <= 80)
            {
                return 1; // nabití
            }

            return 3; // obrana
        }
            private int VyberAkci()
        {
            int volba;

            while (true)
            {
                Console.WriteLine("Vyber akci:");
                Console.WriteLine("1 - Nabít energii");
                Console.WriteLine("2 - Útok");
                Console.WriteLine("3 - Obrana");

                if (int.TryParse(Console.ReadLine(), out volba) && volba >= 1 && volba <= 3)
                    return volba;

                Console.WriteLine("Neplatná volba!\n");
            }
        }

        

        private void VyhodnotKolo(int hracAkce, int pcAkce)
        {
            
            if (hracAkce == 1) hrac.Nabit();
            if (pcAkce == 1) pocitac.Nabit();

            bool hracUtocil = hracAkce == 2 && hrac.MuzeUtocit();
            bool pcUtocil = pcAkce == 2 && pocitac.MuzeUtocit();

            bool hracBrani = hracAkce == 3;
            bool pcBrani = pcAkce == 3;

            
            if (hracUtocil && !pcBrani)
            {
                pocitac.ZtratZivot();
                arena.Zprava("Zasáhl jsi počítač!");
            }

            // útok PC
            if (pcUtocil && !hracBrani)
            {
                hrac.ZtratZivot();
                arena.Zprava("Počítač tě zasáhl!");
            }

            if (hracUtocil && pcBrani)
                arena.Zprava("Počítač se ubránil!");

            if (pcUtocil && hracBrani)
                arena.Zprava("Ubránil jsi útok!");
        }

    }
}
