using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Souboj_bojovníků
{
    internal class Player
    {
        public string Jmeno { get; set; }
        public int Zivoty { get; set; }
        public int Energie { get; set; }

        public Player(string jmeno)
        {
            Jmeno = jmeno;
            Zivoty = 3;

            Energie = 0;
        }

        public void Nabit()
        {
            Energie++;
        }

        public bool MuzeUtocit()
        {
            if (Energie > 0)
            {
                Energie--;
                return true;
            }
            return false;
        }

        public void ZtratZivot()
        {
            Zivoty--;
        }

        public bool JeNazivu()
        {
            return Zivoty > 0;
        }
    }
}

