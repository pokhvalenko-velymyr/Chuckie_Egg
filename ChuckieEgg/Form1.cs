namespace ChuckieEgg
{
    public partial class Form1 : Form
    {
        Mapa mapa;
        Hra hra;
        double cas = 1000;
        public Form1()
        {
            InitializeComponent();
            hra = new Hra();
            mapa = new Mapa(this, hra, ClientSize.Width, ClientSize.Height);
            TimerHry.Enabled = false;
            TimerHry.Interval = 30;
            this.LabelBodyHra.Text = hra.body.ToString();
            this.LabelLevelHra.Text = hra.uroven.ToString();
            mapa.nactiMapu();
            groupBoxMenu.Visible = true;
            groupBoxHra.Visible = false;
            groupBoxVyhra.Visible = false;
            this.labelZivoty.Text = hra.zbyvaZivotu.ToString();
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
            hra.stavHry = novyStav;
            switch (novyStav)
            {
                case StavyHry.bezi:
                    this.labelZivoty.Text = $"{hra.zbyvaZivotu:D2}"; ;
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
                    hra.vynulujHru();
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
            switch (hra.stavHry)
            {
                case StavyHry.bezi:
                    mapa.pohniVsemiPrvky(vsechnyStisknuteSipky);
                    this.Invalidate();
                    this.LabelBodyHra.Text = $"{hra.body:D6}";
                    this.LabelLevelHra.Text = $"{hra.uroven:D2}";
                    this.LabelTimeHra.Text = $"{(int)this.cas:D4}";
                    this.LabelBonusHra.Text = $"{((int)((int)this.cas * 2 / 10) * 10):D4}";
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
                    hra.body += int.Parse(LabelBonusHra.Text);
                    hra.stavHry = StavyHry.bezi;
                    break;
                default:
                    break;
            }
            this.cas -= TimerHry.Interval / 200.0;
            if (this.cas == 0)
            {
                hra.odectiZivotARestartuj();
            }
        }

        List<StisknutaSipka> vsechnyStisknuteSipky = new List<StisknutaSipka>();
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up && !vsechnyStisknuteSipky.Contains(StisknutaSipka.nahoru))
            {
                vsechnyStisknuteSipky.Add(StisknutaSipka.nahoru);
                return true;
            }
            if (keyData == Keys.Down && !vsechnyStisknuteSipky.Contains(StisknutaSipka.dolu))
            {
                vsechnyStisknuteSipky.Add(StisknutaSipka.dolu);
                return true;
            }
            if (keyData == Keys.Left && !vsechnyStisknuteSipky.Contains(StisknutaSipka.doleva))
            {
                vsechnyStisknuteSipky.Add(StisknutaSipka.doleva);
                return true;
            }
            if (keyData == Keys.Right && !vsechnyStisknuteSipky.Contains(StisknutaSipka.doprava))
            {
                vsechnyStisknuteSipky.Add(StisknutaSipka.doprava);
                return true;
            }
            if (keyData == Keys.Space && !vsechnyStisknuteSipky.Contains(StisknutaSipka.skok))
            {
                vsechnyStisknuteSipky.Add(StisknutaSipka.skok);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }   // keyDown could be used, but for future additioans on movement, this approach is used

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    vsechnyStisknuteSipky.Remove(StisknutaSipka.nahoru);
                    break;
                case Keys.Left:
                    vsechnyStisknuteSipky.Remove(StisknutaSipka.doleva);
                    break;
                case Keys.Right:
                    vsechnyStisknuteSipky.Remove(StisknutaSipka.doprava);
                    break;
                case Keys.Down:
                    vsechnyStisknuteSipky.Remove(StisknutaSipka.dolu);
                    break;
                case Keys.Space:
                    vsechnyStisknuteSipky.Remove(StisknutaSipka.skok);
                    break;
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (mapa != null && hra.stavHry == StavyHry.bezi || hra.stavHry == StavyHry.ceka)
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
            cas = 1000;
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
                if (int.Parse(castiRadku[castiRadku.Length - 1]) < hra.body)
                {
                    swv.WriteLine($"{LabelJmenoHra.Text.PadRight(30, ' ')} {hra.body}");
                    swv.WriteLine(radek);
                    zarazeno = true;
                }
                else
                {
                    swv.WriteLine(radek);
                }
            }
            if (!zarazeno)
            {
                swv.Write($"{LabelJmenoHra.Text.PadRight(30, ' ')} {hra.body}");
            }
            else
            {
                swv.Write(srv.ReadToEnd());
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
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}
