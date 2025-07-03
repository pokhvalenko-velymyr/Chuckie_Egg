namespace ChuckieEgg
{
    public partial class Form1 : Form
    {
        Mapa mapa;
        //Graphics g;
        public Form1()
        {
            InitializeComponent();
            //g = CreateGraphics();
            mapa = new Mapa();
            TimerHry.Enabled = true;
            TimerHry.Interval = 100;
            mapa.nactiMapu();

            this.Paint += new PaintEventHandler(this.Form1_Paint);
            this.DoubleBuffered = true;
        }

        private void TimerHry_Tick(object sender, EventArgs e)
        {
            mapa.pohniVsemiPrvky(stisknutaSipka);
            //mapa.nakresliSe(g);
            this.Invalidate();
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
            Graphics g = e.Graphics;
            g.FillRectangle(new SolidBrush(this.BackColor), e.ClipRectangle);
            //e.Graphics.FillRectangle(new SolidBrush(this.BackColor), e.ClipRectangle);
            mapa.nakresliSe(g);
        }
    }
}
