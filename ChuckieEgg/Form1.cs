namespace ChuckieEgg
{
    public partial class Form1 : Form
    {
        Mapa mapa;
        Graphics g;
        public Form1()
        {
            InitializeComponent();
            g = CreateGraphics();
            mapa = new Mapa();
            TimerHry.Enabled = true;
        }

        private void TimerHry_Tick(object sender, EventArgs e)
        {
            mapa.nactiMapu();
            mapa.nakresliSe(g);
        }
    }
}
