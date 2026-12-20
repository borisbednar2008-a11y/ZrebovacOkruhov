using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ZrebovacOkruhov
{
    // Číta a zapisuje okruhy do textového súboru.
    // Jeden riadok = jeden okruh v tvare: Časť;Názov;Známka;bod 1|bod 2|bod 3
    public static class Ulozisko
    {
        // Načíta okruhy zo súboru. Chybné riadky preskočí a ich počet vráti cez "out".
        public static List<Okruh> Nacitaj(string cesta, out int chybneRiadky)
        {
            List<Okruh> okruhy = new List<Okruh>();
            chybneRiadky = 0;

            foreach (string riadok in File.ReadAllLines(cesta, Encoding.UTF8))
            {
                // Prázdny riadok nie je chyba, len ho preskočíme.
                if (riadok.Trim() == "")
                {
                    continue;
                }

                Okruh okruh = PrecitajRiadok(riadok);
                if (okruh == null)
                {
                    chybneRiadky++;
                }
                else
                {
                    okruhy.Add(okruh);
                }
            }

            return okruhy;
        }

        // Zapíše všetky okruhy. Pôvodný obsah súboru sa prepíše.
        public static void Uloz(string cesta, List<Okruh> okruhy)
        {
            List<string> riadky = new List<string>();
            foreach (Okruh okruh in okruhy)
            {
                riadky.Add(okruh.Cast + ";" + okruh.Nazov + ";" + okruh.Znamka +
                    ";" + string.Join("|", okruh.Body));
            }
            File.WriteAllLines(cesta, riadky, Encoding.UTF8);
        }

        // Z jedného riadku vyrobí okruh. Ak je riadok chybný, vráti null.
        private static Okruh PrecitajRiadok(string riadok)
        {
            string[] casti = riadok.Split(';');

            // Časť a názov sú povinné, známka a body nie. Preto sú povolené 2 až 4 hodnoty.
            if (casti.Length < 2 || casti.Length > 4)
            {
                return null;
            }

            string cast = casti[0].Trim();
            string nazov = casti[1].Trim();

            if (cast != Okruh.Literatura && cast != Okruh.JazykASloh)
            {
                return null;
            }
            if (nazov == "")
            {
                return null;
            }

            int znamka = 0;
            if (casti.Length >= 3)
            {
                // TryParse na rozdiel od Parse nespadne, keď text nie je číslo.
                bool jeCislo = int.TryParse(casti[2], out znamka);
                if (!jeCislo || znamka < 0 || znamka > 5)
                {
                    return null;
                }
            }

            Okruh okruh = new Okruh(cast, nazov, znamka);
            if (casti.Length == 4)
            {
                // Body sú v súbore oddelené zvislou čiarou.
                foreach (string bod in casti[3].Split('|'))
                {
                    if (bod.Trim() != "")
                    {
                        okruh.Body.Add(bod.Trim());
                    }
                }
            }
            return okruh;
        }
    }
}
