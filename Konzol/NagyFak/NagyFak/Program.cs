using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NagyFak
{
    internal class Program
    {
        static List<Fa> fak = new List<Fa>();
        static List<Telepules> telepulesek = new List<Telepules>();
        class Fa
        {
            public int Azon;
            public string Faj;
            public int Kormeret;
            public int TelepulesId;
            public int Mereseve;
            public string TelepulesNev;
            public int MegyeId;

            public Fa(int azon, string faj, int kormeret, int telepulesId, int mereseve, string telepulesNev, int megyeId)
            {
                Azon = azon;
                Faj = faj;
                Kormeret = kormeret;
                TelepulesId = telepulesId;
                Mereseve = mereseve;
                TelepulesNev = telepulesNev;
                MegyeId = megyeId;
            }
            public override string ToString()
            {
                return Azon + ";" + Faj + ";" + Kormeret + ";" + TelepulesId + ";" + Mereseve + ";" + TelepulesNev + ";" + MegyeId;
            }
        }
        class Telepules
        {
            public int Id;
            public string TelepulesNev;
            public int MegyeId;

            public Telepules(int id, string telepulesNev, int megyeId)
            {
                Id = id;
                TelepulesNev = telepulesNev;
                MegyeId = megyeId;
            }
        }
        static void Main(string[] args)
        {
            Beolvas();
            Console.WriteLine("5. Feladat: A beolvasás sikeres volt.");
            Console.WriteLine("6. Feladat: A beolvasás sikeres volt.");

            var legnagyobbKormeret = fak.OrderByDescending(x => x.Kormeret).First();
            Console.WriteLine("7. Feladat: A legnagyobb körméretű fa " + legnagyobbKormeret.TelepulesNev + " Településen található. Fajtája: " + legnagyobbKormeret.Faj + " Körmérete: " + legnagyobbKormeret.Kormeret + " cm");

            Console.WriteLine("Kérem adja meg a fa fajtát:");

            string faj = Console.ReadLine();

            var keresettFaj = fak.Where(x => x.Faj == faj);
            StreamWriter sw = new StreamWriter(faj + ".csv");

            if (keresettFaj.Count() > 0)
            {
                foreach (var x in keresettFaj)
                    sw.WriteLine(x);
                sw.Close();
            }

            else
            {
                sw.WriteLine("Nincs ilyen fája a településeknek.");
                sw.Close();
            }


        }

        public static void Beolvas()
        {
            string[] sorok1 = System.IO.File.ReadAllLines("telepules.csv");

            for (int i = 1; i < sorok1.Length; i++)
            {
                string [] adat = sorok1[i].Split(';');
                telepulesek.Add(new Telepules(int.Parse(adat[0]), adat[1], int.Parse(adat[2])));
            }



            string[] sorok = System.IO.File.ReadAllLines("fak.csv");
            for (int i = 1; i < sorok.Length; i++)
            {
                string[] adat = sorok[i].Split(';');
                for (int j = 0; j< telepulesek.Count; j++)
                {
                    if (telepulesek[j].Id == int.Parse(adat[3]))
                    {
                        adat[5] = telepulesek[j].TelepulesNev;
                        adat[6] = telepulesek[j].MegyeId.ToString();
                    }
                }
                fak.Add(new Fa(int.Parse(adat[0]), adat[1], int.Parse(adat[2]), int.Parse(adat[3]), int.Parse(adat[4]), adat[5], int.Parse(adat[6])));
            }
        }
    }
}
