namespace ChuckieEgg
{
    public partial class Form1 : Form
    {
        Mapa mapa;
        int cas = 1000;
        string jmenoHrace;
        public Form1()
        {
            InitializeComponent();
            mapa = new Mapa(ClientSize.Width, ClientSize.Height);
            TimerHry.Enabled = false;
            TimerHry.Interval = 100;
            this.LabelBodyHra.Text = mapa.body.ToString();
            this.LabelLevelHra.Text = mapa.uroven.ToString();
            mapa.nactiMapu();
            groupBoxMenu.Visible = true;
            groupBoxHra.Visible = false;
            groupBoxVyhra.Visible = false;
            this.labelZivoty.Text = mapa.pocetZivotu.ToString();
            nagrajVysledky();

            this.Paint += new PaintEventHandler(this.Form1_Paint);
            this.DoubleBuffered = true;
        }
        private void nagrajVysledky()
        {
            StreamReader rv = new StreamReader("../../../vysledky.txt", true);
            richTextBoxScores.Text = rv.ReadToEnd();
            rv.Close();
        }
        private void zmenaStavuHry(StavyHry novyStav)
        {
            mapa.stavHry = novyStav;
            switch (novyStav)
            {
                case StavyHry.bezi:
                    this.labelZivoty.Text = $"{mapa.pocetZivotu:D2}"; ;
                    this.TimerHry.Enabled = true;
                    this.groupBoxHra.Visible = true;
                    this.groupBoxMenu.Visible = false;
                    break;
                case StavyHry.prohra:
                    this.groupBoxHra.Visible = false;
                    this.groupBoxMenu.Visible = true;
                    break;
                case StavyHry.vyhra:
                    this.groupBoxHra.Visible = false;
                    this.groupBoxVyhra.Visible = true;
                    break;
                case StavyHry.menu:
                    this.groupBoxHra.Visible = false;
                    this.groupBoxVyhra.Visible = false;
                    this.groupBoxMenu.Visible = true;
                    mapa.vynulujMapu(); // might not be an optimal place
                    break;
                case StavyHry.ceka:
                    this.timerCekani.Enabled = true;
                    break;
                default:
                    break;
            }

        }

        private void TimerHry_Tick(object sender, EventArgs e)
        {
            switch (mapa.stavHry)
            {
                case StavyHry.bezi:
                    mapa.pohniVsemiPrvky(stisknutaSipka);
                    this.Invalidate();
                    this.LabelBodyHra.Text = $"{mapa.body:D6}";
                    this.LabelLevelHra.Text = $"{mapa.uroven:D2}";
                    this.LabelTimeHra.Text = $"{this.cas:D4}";
                    this.LabelBonusHra.Text = $"{((int)(this.cas * 2 / 10) * 10):D4}";
                    this.labelVejce.Text = $"{mapa.pocetVejec:D4}";
                    break;
                case StavyHry.prohra:
                    this.TimerHry.Enabled = false;
                    zmenaStavuHry(StavyHry.prohra);
                    break;
                case StavyHry.menu:
                    zmenaStavuHry(StavyHry.menu);
                    this.TimerHry.Enabled = false;
                    break;
                case StavyHry.vyhra:
                    this.TimerHry.Enabled = false;
                    zmenaStavuHry(StavyHry.vyhra);
                    break;
                case StavyHry.ceka:
                    this.TimerHry.Enabled = false;
                    zmenaStavuHry(StavyHry.ceka);
                    break;
                case StavyHry.dalsiUroven:
                    this.cas = 1000;
                    mapa.body += int.Parse(LabelBonusHra.Text);
                    mapa.stavHry = StavyHry.bezi;
                    break;
                default:
                    break;
            }
            this.cas -= TimerHry.Interval / 100;
            if (this.cas == 0)
            {
                mapa.odectiZivotARestartuj();
            }
        }

        StisknutaSipka stisknutaSipka = StisknutaSipka.zadna;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up) // Might want to rework it, so that farmer jumps and still moves
            {
                stisknutaSipka = StisknutaSipka.nahoru;
                return true;
            }
            if (keyData == Keys.Down)
            {
                stisknutaSipka = StisknutaSipka.dolu;
                return true;
            }
            if (keyData == Keys.Left)
            {
                stisknutaSipka = StisknutaSipka.doleva;
                return true;
            }
            if (keyData == Keys.Right)
            {
                stisknutaSipka = StisknutaSipka.doprava;
                return true;
            }
            if (keyData == Keys.Space)
            {
                stisknutaSipka = StisknutaSipka.skok;
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            stisknutaSipka = StisknutaSipka.zadna;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (mapa != null && mapa.stavHry == StavyHry.bezi)
            {
                Graphics g = e.Graphics;
                g.FillRectangle(new SolidBrush(this.BackColor), e.ClipRectangle);
                mapa.nakresliSe(g);
            }
        }

        private void buttonZacitHru_Click(object sender, EventArgs e)
        {
            zmenaStavuHry(StavyHry.bezi);
            LabelJmenoHra.Text = textBoxJmeno.Text;
        }

        private void timerCekani_Tick(object sender, EventArgs e)
        {
            mapa.posunPohyblivePrvkyZpet();
            zmenaStavuHry(StavyHry.bezi);
            this.timerCekani.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            zmenaStavuHry(StavyHry.menu);
        }

        private void ZaradVysledkyDoSouboru()
        {
            // pøiøadi nový záznam na správné místo, soubor se ète po øádcích, takže mùže být libovolnì dlouhý
            bool zarazeno = false;
            StreamReader srv = new StreamReader("../../../vysledky.txt");
            StreamWriter swv = new StreamWriter("../../../vysledky0.txt", false);
            while (!srv.EndOfStream && !zarazeno)
            {
                string radek = srv.ReadLine();
                string[] castiRadku = radek.Split(' ', StringSplitOptions.TrimEntries);
                if (int.Parse(castiRadku[castiRadku.Length - 1]) < mapa.body)
                {
                    swv.WriteLine($"{LabelJmenoHra.Text.PadRight(30, ' ')} {mapa.body}");
                    zarazeno = true;
                }
                swv.WriteLine(radek);
            }
            if (!zarazeno)
            {
                swv.WriteLine($"{LabelJmenoHra.Text.PadRight(30, ' ')} {mapa.body}");
            }
            else
            {
                swv.WriteLine(srv.ReadToEnd());
            }
            srv.Close();
            swv.Close();
            srv = new StreamReader("../../../vysledky0.txt");
            swv = new StreamWriter("../../../vysledky.txt", false);
            swv.WriteLine(srv.ReadToEnd());
            srv.Close();
            swv.Close();
            nagrajVysledky();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ZaradVysledkyDoSouboru();
            zmenaStavuHry(StavyHry.menu);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (mapa != null)
            {
                mapa.aktualizujVelikostOkna(ClientSize.Width, ClientSize.Height);
            }
        }
    }
}
