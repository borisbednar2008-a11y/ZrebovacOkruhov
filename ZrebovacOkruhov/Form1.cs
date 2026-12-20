using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace ZrebovacOkruhov
{
    public partial class Form1 : Form
    {
        // Fázy skúšky. Podľa nich vieme, čo sa práve deje a ktoré tlačidlá povoliť.
        private enum Faza
        {
            Necinna,
            Priprava,
            Odpoved,
            Hodnotenie
        }

        private const string VsetkyCasti = "Všetky okruhy";

        // Súbory sú v rovnakom priečinku ako spustený program.
        // Predvolené okruhy iba čítame, zmeny a známky ukladáme do vlastného súboru.
        private string suborPredvolene = Path.Combine(Application.StartupPath, "predvolene_okruhy.txt");
        private string suborMoje = Path.Combine(Application.StartupPath, "moje_okruhy.txt");

        private Zrebovac zrebovac = new Zrebovac();
        private List<Okruh> okruhy = new List<Okruh>();

        private Faza faza = Faza.Necinna;
        private Okruh aktualny = null;   // práve vyžrebovaný okruh
        private DateTime koniecFazy;     // čas, kedy sa má fáza skončiť

        public Form1()
        {
            InitializeComponent();

            cbFilter.Items.Add(VsetkyCasti);
            cbFilter.Items.Add(Okruh.Literatura);
            cbFilter.Items.Add(Okruh.JazykASloh);

            cbNovaCast.Items.Add(Okruh.Literatura);
            cbNovaCast.Items.Add(Okruh.JazykASloh);
            cbNovaCast.SelectedIndex = 0;

            NacitajPriStarte();

            // Výber položky spustí cbFilter_SelectedIndexChanged, ktorý naplní tabuľku.
            cbFilter.SelectedIndex = 0;
            NastavFazu(Faza.Necinna);
        }

        // ---------- Načítanie a ukladanie ----------

        private void NacitajPriStarte()
        {
            // Pri prvom spustení vlastný súbor neexistuje, preto vezmeme predvolené okruhy.
            string cesta = suborPredvolene;
            if (File.Exists(suborMoje))
            {
                cesta = suborMoje;
            }
            if (!File.Exists(cesta))
            {
                return; // začneme s prázdnym zoznamom
            }

            try
            {
                int chybne;
                okruhy = Ulozisko.Nacitaj(cesta, out chybne);

                if (chybne > 0)
                {
                    // Pred ďalším uložením si odložíme kópiu, aby sa chybné riadky nestratili.
                    File.Copy(cesta, suborMoje + ".zaloha", true);
                    MessageBox.Show("Počet preskočených chybných riadkov: " + chybne +
                        "\nPôvodný súbor je odložený ako moje_okruhy.txt.zaloha.",
                        "Chyba v súbore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception chyba)
            {
                MessageBox.Show("Okruhy sa nepodarilo načítať.\n" + chyba.Message,
                    "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UlozOkruhy()
        {
            try
            {
                Ulozisko.Uloz(suborMoje, okruhy);
            }
            catch (Exception chyba)
            {
                MessageBox.Show("Zmeny sa nepodarilo uložiť.\n" + chyba.Message,
                    "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Tabuľka okruhov ----------

        // Vráti iba okruhy z časti, ktorá je vybraná v rozbaľovacom zozname.
        private List<Okruh> VybraneOkruhy()
        {
            string filter = cbFilter.Text;
            List<Okruh> vybrane = new List<Okruh>();
            foreach (Okruh okruh in okruhy)
            {
                if (filter == VsetkyCasti || okruh.Cast == filter)
                {
                    vybrane.Add(okruh);
                }
            }
            return vybrane;
        }

        // Vymaže tabuľku a naplní ju nanovo podľa zoznamu okruhov.
        private void ObnovTabulku()
        {
            dgvOkruhy.Rows.Clear();
            foreach (Okruh okruh in VybraneOkruhy())
            {
                // Neohodnotený okruh má namiesto známky pomlčku.
                string znamka = "–";
                if (okruh.Znamka != 0)
                {
                    znamka = okruh.Znamka.ToString();
                }
                int index = dgvOkruhy.Rows.Add(okruh.Cast, okruh.Nazov, znamka, okruh.PocetListkov);

                // Do Tag si odložíme celý okruh, aby sme pri mazaní vedeli, čo riadok predstavuje.
                dgvOkruhy.Rows[index].Tag = okruh;
            }
            dgvOkruhy.ClearSelection();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObnovTabulku();
        }

        // Zistí, či už okruh v zozname je. Veľkosť písmen nerozhoduje.
        private bool OkruhExistuje(string cast, string nazov)
        {
            foreach (Okruh okruh in okruhy)
            {
                if (okruh.Cast == cast &&
                    string.Equals(okruh.Nazov, nazov, StringComparison.CurrentCultureIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private void btnPridat_Click(object sender, EventArgs e)
        {
            string cast = cbNovaCast.Text;
            string nazov = txtNovyOkruh.Text.Trim();

            // Skontrolujeme vstup. Prázdny text chyby znamená, že je všetko v poriadku.
            string chyba = "";
            if (nazov == "")
            {
                chyba = "Napíš názov okruhu.";
            }
            else if (nazov.Contains(";"))
            {
                chyba = "Názov nesmie obsahovať bodkočiarku, oddeľuje údaje v súbore.";
            }
            else if (OkruhExistuje(cast, nazov))
            {
                chyba = "Tento okruh už v zozname je.";
            }

            // ErrorProvider pri poli zobrazí červenú ikonu, pri prázdnom texte ju skryje.
            errorProvider1.SetError(txtNovyOkruh, chyba);
            if (chyba != "")
            {
                txtNovyOkruh.Focus();
                return;
            }

            okruhy.Add(new Okruh(cast, nazov, 0));
            UlozOkruhy();
            txtNovyOkruh.Clear();
            ObnovTabulku();
        }

        private void txtNovyOkruh_TextChanged(object sender, EventArgs e)
        {
            // Keď používateľ začne vstup opravovať, starú chybu skryjeme.
            errorProvider1.SetError(txtNovyOkruh, "");
        }

        private void btnVymazat_Click(object sender, EventArgs e)
        {
            if (dgvOkruhy.SelectedRows.Count == 0)
            {
                MessageBox.Show("Najprv klikni v tabuľke na okruh, ktorý chceš vymazať.",
                    "Nič nie je vybrané", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Okruh okruh = (Okruh)dgvOkruhy.SelectedRows[0].Tag;
            DialogResult odpoved = MessageBox.Show("Naozaj vymazať tento okruh?\n\n" + okruh.Nazov,
                "Vymazanie okruhu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (odpoved == DialogResult.Yes)
            {
                okruhy.Remove(okruh);
                UlozOkruhy();
                ObnovTabulku();
            }
        }

        // ---------- Kontrolný zoznam bodov ----------

        // Počas skúšky pracujeme s vyžrebovaným okruhom, inak s riadkom vybraným v tabuľke.
        private Okruh OkruhPreBody()
        {
            if (aktualny != null)
            {
                return aktualny;
            }
            if (dgvOkruhy.SelectedRows.Count == 0)
            {
                return null;
            }
            return (Okruh)dgvOkruhy.SelectedRows[0].Tag;
        }

        // Naplní kontrolný zoznam. Všetky body budú na začiatku nezaškrtnuté.
        private void ObnovBody()
        {
            clbBody.Items.Clear();
            Okruh okruh = OkruhPreBody();

            if (okruh == null)
            {
                lblKontrola.Text = "Vyber okruh v záložke Okruhy.";
            }
            else if (faza == Faza.Priprava || faza == Faza.Odpoved)
            {
                // Počas skúšky body neukážeme, inak by slúžili ako ťahák.
                lblKontrola.Text = "Body sa zobrazia po skončení odpovede.";
            }
            else
            {
                lblKontrola.Text = okruh.Nazov;
                if (okruh.Body.Count == 0)
                {
                    lblKontrola.Text += "\nTento okruh nemá zadané body.";
                }
                foreach (string bod in okruh.Body)
                {
                    clbBody.Items.Add(bod);
                }
            }

            UkazSpomenute(0);
        }

        // Vypíše, koľko bodov je zaškrtnutých, a po odpovedi podľa toho navrhne známku.
        private void UkazSpomenute(int pocet)
        {
            int spolu = clbBody.Items.Count;
            if (spolu == 0)
            {
                lblSpomenute.Text = "";
                return;
            }

            int percenta = pocet * 100 / spolu;
            lblSpomenute.Text = "Spomenuté: " + pocet + " z " + spolu + " (" + percenta + " %)";

            if (faza == Faza.Hodnotenie)
            {
                nudZnamka.Value = NavrhniZnamku(percenta);
            }
        }

        // Hranice sú z klasifikačného poriadku našej školy.
        // Je to iba návrh, používateľ môže známku pred uložením zmeniť.
        private int NavrhniZnamku(int percenta)
        {
            if (percenta >= 90) return 1;
            if (percenta >= 76) return 2;
            if (percenta >= 61) return 3;
            if (percenta >= 46) return 4;
            return 5;
        }

        private void clbBody_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // Udalosť príde ešte pred zmenou, preto práve kliknutý bod pripočítame alebo odpočítame sami.
            int pocet = clbBody.CheckedItems.Count;
            if (e.NewValue == CheckState.Checked)
            {
                pocet++;
            }
            else
            {
                pocet--;
            }
            UkazSpomenute(pocet);
        }

        private void dgvOkruhy_SelectionChanged(object sender, EventArgs e)
        {
            ObnovBody();
        }

        // ---------- Priebeh skúšky ----------

        private void btnZrebovat_Click(object sender, EventArgs e)
        {
            Okruh okruh = zrebovac.Vyzrebuj(VybraneOkruhy());
            if (okruh == null)
            {
                MessageBox.Show("V tejto časti nie sú žiadne okruhy. Najprv nejaký pridaj.",
                    "Niet z čoho žrebovať", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            aktualny = okruh;
            NastavFazu(Faza.Priprava);
        }

        // Prepne skúšku do novej fázy a podľa nej nastaví celé okno.
        private void NastavFazu(Faza nova)
        {
            faza = nova;
            timer1.Stop();
            progressBar1.Value = 0;

            switch (faza)
            {
                case Faza.Necinna:
                    aktualny = null;
                    lblOkruh.Text = "Stlač Žrebovať a vytiahni si okruh.";
                    lblFaza.Text = "Pripravené";
                    lblCas.Text = "00:00";
                    break;

                case Faza.Priprava:
                    lblOkruh.Text = aktualny.Nazov;
                    lblFaza.Text = "Príprava";
                    SpustiOdpocet((int)nudPriprava.Value);
                    break;

                case Faza.Odpoved:
                    lblFaza.Text = "Odpoveď";
                    SpustiOdpocet((int)nudOdpoved.Value);
                    break;

                case Faza.Hodnotenie:
                    lblFaza.Text = "Koniec. Ohodnoť svoju odpoveď.";
                    lblCas.Text = "00:00";
                    break;
            }

            // Povolíme iba to, čo má v danej fáze zmysel.
            bool necinna = faza == Faza.Necinna;
            bool bezi = faza == Faza.Priprava || faza == Faza.Odpoved;
            bool hodnotenie = faza == Faza.Hodnotenie;

            btnZrebovat.Enabled = necinna;
            cbFilter.Enabled = necinna;
            nudPriprava.Enabled = necinna;
            nudOdpoved.Enabled = necinna;
            btnPridat.Enabled = necinna;
            btnVymazat.Enabled = necinna;

            btnDalej.Enabled = bezi;
            btnStop.Enabled = !necinna;

            nudZnamka.Enabled = hodnotenie;
            btnOhodnotit.Enabled = hodnotenie;

            // Po odpovedi otvoríme kontrolný zoznam, inak ukážeme tabuľku okruhov.
            ObnovBody();
            if (hodnotenie)
            {
                tabControl1.SelectedTab = tabKontrola;
            }
            else
            {
                tabControl1.SelectedTab = tabOkruhy;
            }
        }

        private void SpustiOdpocet(int minuty)
        {
            // Zapamätáme si čas konca. Je to presnejšie ako odčítavať sekundu
            // pri každom tiknutí, lebo Timer môže občas mierne meškať.
            koniecFazy = DateTime.Now.AddMinutes(minuty);
            progressBar1.Maximum = minuty * 60;
            UkazCas();
            timer1.Start();
        }

        // Prepočíta zostávajúci čas, zobrazí ho a vráti počet sekúnd.
        private int UkazCas()
        {
            int zostava = (int)Math.Ceiling((koniecFazy - DateTime.Now).TotalSeconds);

            // Hodnota musí ostať medzi 0 a maximom, inak by ProgressBar vyhodil chybu.
            if (zostava < 0)
            {
                zostava = 0;
            }
            if (zostava > progressBar1.Maximum)
            {
                zostava = progressBar1.Maximum;
            }

            lblCas.Text = (zostava / 60).ToString("00") + ":" + (zostava % 60).ToString("00");
            progressBar1.Value = progressBar1.Maximum - zostava;
            return zostava;
        }

        // Timer túto metódu volá štyrikrát za sekundu.
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (UkazCas() == 0)
            {
                SystemSounds.Exclamation.Play();
                DalsiaFaza();
            }
        }

        // Po príprave nasleduje odpoveď, po odpovedi hodnotenie.
        private void DalsiaFaza()
        {
            if (faza == Faza.Priprava)
            {
                NastavFazu(Faza.Odpoved);
            }
            else if (faza == Faza.Odpoved)
            {
                NastavFazu(Faza.Hodnotenie);
            }
        }

        private void btnDalej_Click(object sender, EventArgs e)
        {
            DalsiaFaza();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            // Pokus sa zruší bez známky.
            NastavFazu(Faza.Necinna);
        }

        private void btnOhodnotit_Click(object sender, EventArgs e)
        {
            // Nová známka zmení počet lístkov, teda aj šancu pri ďalšom žrebovaní.
            aktualny.Znamka = (int)nudZnamka.Value;
            UlozOkruhy();
            ObnovTabulku();
            NastavFazu(Faza.Necinna);
        }
    }
}
