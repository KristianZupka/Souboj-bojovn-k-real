namespace Souboj_bojovníků
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arena arena = new Arena();

            bool programBezi = true;

            while (programBezi)
            {
                int volba = arena.ZobrazMenu();

                switch (volba)
                {
                    case 1:

                        bool hratZnovu;

                        do
                        {
                            Player hrac = new Player("Hráč");
                            Player pocitac = new Player("Počítač");

                            Hra hra = new Hra(hrac, pocitac, arena);

                            hra.Spustit();

                            hratZnovu = arena.ChcesHratZnovu();

                        } while (hratZnovu);

                        break;

                    case 2:

                        programBezi = false;
                        break;
                }
            }
        }

    }
}
