using System.Collections.Generic;

namespace ZrebovacOkruhov
{
    // Jeden maturitný okruh. Trieda iba drží údaje a vie povedať, koľko má lístkov.
    public class Okruh
    {
        // Povolené časti slovenčiny. Používa ich okno aj načítanie zo súboru.
        public const string Literatura = "Literatúra";
        public const string JazykASloh = "Jazyk a sloh";

        public string Cast { get; set; }
        public string Nazov { get; set; }

        // Posledná známka 1 až 5. Nula znamená, že okruh ešte nebol ohodnotený.
        public int Znamka { get; set; }

        // Body, ktoré treba pri odpovedi spomenúť.
        public List<string> Body { get; set; } = new List<string>();

        public Okruh(string cast, string nazov, int znamka)
        {
            Cast = cast;
            Nazov = nazov;
            Znamka = znamka;
        }

        // Počet lístkov v klobúku. Horšia známka = viac lístkov = väčšia šanca.
        // Neohodnotený okruh dostane stred, teda 3 lístky.
        public int PocetListkov
        {
            get
            {
                if (Znamka == 0)
                {
                    return 3;
                }
                return Znamka;
            }
        }
    }
}
