using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace keno
{
    class NapiKeno
    {
        public int ev { get; set; }
        public int het { get; set; }
        public int nap { get; set; }
        public string huzasDatum { get; set; }
        public List<int> huzottSzamok { get; set; }

        public NapiKeno(string sor)
        {
            string[] reszek = sor.Split(';');
            ev = int.Parse(reszek[0]);
            het = int.Parse(reszek[1]);
            nap = int.Parse(reszek[2]);
            huzasDatum = reszek[3];
            huzottSzamok = new List<int>();
            for (int i = 4; i < reszek.Length; i++)
            {
                if (int.TryParse(reszek[i], out int szam))
                    huzottSzamok.Add(szam);
            }
        }

        public int TalalatSzam(List<int> tippek)
        {
            return tippek.Count(t => huzottSzamok.Contains(t));
        }

        public bool Helyes
        {
            get
            {
                return huzottSzamok.Count == 20 && huzottSzamok.Distinct().Count() == 20;
            }
        }
    }

    class Program
    {
        static int Szorzo(NapiKeno keno, List<int> tippek)
        {
            Dictionary<string, int> nyeroParok = new Dictionary<string, int>()
            {
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };
            int jatekTipus = tippek.Count;
            int talalatokSzama = keno.TalalatSzam(tippek);
            string kulcs = jatekTipus + "-" + talalatokSzama;

            if (nyeroParok.ContainsKey(kulcs))
                return nyeroParok[kulcs];
            else
                return 0;
        }

        static void Main(string[] args)
        {
            // 6. feladat: Beolvasás
            List<NapiKeno> huzasok = new List<NapiKeno>();
            string fajlNev = "huzasok.csv";
            if (!File.Exists(fajlNev))
                fajlNev = "johuzasok.csv";

            string[] sorok = File.ReadAllLines(fajlNev);
            // Első sor fejléc, kihagyjuk
            for (int i = 1; i < sorok.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(sorok[i]))
                    huzasok.Add(new NapiKeno(sorok[i]));
            }
            Console.WriteLine("6. feladat: Allomany beolvasasa sikeres!");

            // 7. feladat: Hibás sorok száma
            int hibasSorok = huzasok.Count(h => !h.Helyes);
            Console.WriteLine("7. feladat: Hibas sorok szama:" + hibasSorok);

            List<NapiKeno> hibatlanHuzasok = huzasok.Where(h => h.Helyes).ToList();

            // 9. feladat: Nyeremény számítása az utolsó napon
            Console.WriteLine("9. feladat: Nyeremeny szamitasa");
            NapiKeno utolsoNap = hibatlanHuzasok.Last();

            List<int> tippek = null;
            while (tippek == null)
            {
                Console.Write("Kerem a tippjet! Vesszővel elvalasztva sorolja fel a szamokat:");
                string tippInput = Console.ReadLine();
                string[] tippReszek = tippInput.Split(',');
                List<int> ideiglenesTippek = new List<int>();
                bool hibas = false;
                foreach (string t in tippReszek)
                {
                    if (int.TryParse(t.Trim(), out int szam))
                        ideiglenesTippek.Add(szam);
                    else
                        hibas = true;
                }
                if (hibas || ideiglenesTippek.Count < 1 || ideiglenesTippek.Count > 10)
                    Console.WriteLine("A jatektipus 1..10 lehet!");
                else
                    tippek = ideiglenesTippek;
            }

            int fogadasiOsszeg = 0;
            while (fogadasiOsszeg == 0)
            {
                Console.Write("Kerem a fogadasi osszeget! :");
                string osszeInput = Console.ReadLine();
                if (int.TryParse(osszeInput, out int osszeg))
                {
                    if (osszeg >= 200 && osszeg <= 1000 && osszeg % 200 == 0)
                        fogadasiOsszeg = osszeg;
                    else
                        Console.WriteLine("Hibas osszeg!");
                }
                else
                    Console.WriteLine("Hibas osszeg!");
            }

            int tet = fogadasiOsszeg / 200;
            int szorzo = Szorzo(utolsoNap, tippek);
            if (szorzo == 0)
                Console.WriteLine("Sajnos nem nyert!");
            else
                Console.WriteLine("Nyeremenye:" + (szorzo * tet * 200));

            // 10. feladat: 2020-as 8-as játék
            Console.WriteLine("10. feladat:");
            Console.WriteLine("8-as jatek 2020-ban, tet:4X [17,28,32,44,54,63,72,75]");
            List<int> tippek2020 = new List<int> { 17, 28, 32, 44, 54, 63, 72, 75 };
            int tetSzorzo = 4;
            int jatekAr = 200 * tetSzorzo; // 800 Ft per nap

            var huzasok2020 = hibatlanHuzasok.Where(h => h.ev == 2020).ToList();

            int osszesenKoltott = huzasok2020.Count * jatekAr;
            int osszesenNyert = 0;

            foreach (var h in huzasok2020)
            {
                int sz = Szorzo(h, tippek2020);
                if (sz > 0)
                {
                    int nyeremeny = sz * tetSzorzo * 200;
                    osszesenNyert += nyeremeny;
                    Console.WriteLine(h.huzasDatum + " - " + nyeremeny);
                }
            }

            Console.WriteLine("Osszesen " + osszesenKoltott + " Ft-ot koltott Kenora");
            Console.WriteLine("Osszesen " + osszesenNyert + " Ft-ot nyert");
        }
    }
}