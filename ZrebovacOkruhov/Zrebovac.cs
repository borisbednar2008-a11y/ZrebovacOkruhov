using System;
using System.Collections.Generic;

namespace ZrebovacOkruhov
{
    // Stará sa iba o náhodný výber okruhu.
    public class Zrebovac
    {
        // Random vytvoríme raz a používame ho stále dookola.
        private Random nahoda = new Random();

        // Okruh z minulého žrebovania, aby neprišiel dvakrát po sebe.
        private Okruh posledny = null;

        // Vyberie jeden okruh zo zoznamu. Ak je zoznam prázdny, vráti null.
        public Okruh Vyzrebuj(List<Okruh> okruhy)
        {
            // Do klobúka dáme všetky okruhy okrem posledného.
            // Ak je okruh iba jeden, musí ísť do klobúka aj keď bol posledný.
            List<Okruh> klobuk = new List<Okruh>();
            foreach (Okruh okruh in okruhy)
            {
                if (okruh != posledny || okruhy.Count == 1)
                {
                    klobuk.Add(okruh);
                }
            }

            if (klobuk.Count == 0)
            {
                return null;
            }

            // Spočítame všetky lístky v klobúku.
            int spolu = 0;
            foreach (Okruh okruh in klobuk)
            {
                spolu += okruh.PocetListkov;
            }

            // Vytiahneme číslo lístka od 0 po spolu - 1.
            int listok = nahoda.Next(spolu);

            // Hľadáme, komu lístok patrí. Príklad: A má 1 lístok, B má 5.
            // Lístok 0 patrí A, lístky 1 až 5 patria B.
            foreach (Okruh okruh in klobuk)
            {
                if (listok < okruh.PocetListkov)
                {
                    posledny = okruh;
                    return okruh;
                }

                // Lístok nepatrí tomuto okruhu, preskočíme jeho lístky.
                listok -= okruh.PocetListkov;
            }

            // Sem sa program nedostane, ale prekladač vyžaduje návratovú hodnotu.
            return null;
        }
    }
}
