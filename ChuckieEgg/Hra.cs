using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChuckieEgg
{
    public abstract class Prvek
    {
        public abstract Bitmap MujStatickyObrazek();
        public int sirkaPostavy, vyskaPostavy;
    }

    public abstract class PohyblivyPrvek:Prvek
    {
        //public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        public int x;
        public int y;
        public PohyblivyPrvek(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

         //private enum Smery { kuHraci, odHrace, vpravo, vlevo };
        //private Smery smer = Smery.kuHraci;

        public abstract void presunSe();
    }

    class Podlaha:Prvek
    {
        public Podlaha()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
        }
        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/podlaha.png");
            return new Bitmap("../../../obrazky/podlaha16.png");
        }
    }
    public class Farmar:PohyblivyPrvek
    {
        public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        private enum Smery { kuHraci, odHrace, vpravo, vlevo };
        private Smery smer = Smery.kuHraci;
        public Farmar(int x, int y):base(x,y) {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 32;
        }
        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/farmar.png");
            return new Bitmap("../../../obrazky/farmar.png");
        }
        public override void presunSe()
        {
            //Switch musí spíš odpovidát tlačitku

            //switch (smer)
            //{
            //    case Smery.vpravo:
            //        ++x;
            //        //Mapa.PosunMe(this, 1, 0);
            //        break;
            //    case Smery.vlevo:
            //        --x;
            //        //Mapa.PosunMe(this, -1, 0);
            //        break;
            //    case Smery.odHrace:
            //        --x;
            //        //Mapa.PosunMe(this, -1, 0);
            //        break;
            //}
        }
    }

    public class Kure : PohyblivyPrvek {
        public int x;
        public int y;
        public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        private enum Smery { kuHraci, odHrace, vpravo, vlevo };
        private Smery smer = Smery.kuHraci;
        public Kure(int x, int y) : base(x, y) {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 32;
        }

        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/kure.png");
            return new Bitmap("../../../obrazky/kure.png");
        }
        public override void presunSe()
        {
            throw new NotImplementedException();
        }
    }

    public class Zebrik:Prvek
    {
        public Zebrik()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
        }
        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/zerbik.png");
            return new Bitmap("../../../obrazky/zebrik16.png");
        }
    }
    public class Vejce:Prvek
    {

        public Vejce()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
        }
        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/zerbik.png");
            return new Bitmap("../../../obrazky/vejce16.png");
        }
    }
    public class Seminka:Prvek
    {
        public Seminka()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
        }
        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/seminka.png");
            return new Bitmap("../../../obrazky/seminka16.png");
        }
    }

    class Mapa
    {
        int vyska, sirka;
        int vyskaPrvku = 16, sirkaPrvku = 32;
        double zvetseni = 1.5;
        int volneMistoNahore = 32 * 3;
        char[,] pole;
        public List<PohyblivyPrvek> pohyblivePrvky = new List<PohyblivyPrvek>();
        Podlaha podlaha = new Podlaha();
        Seminka seminka = new Seminka();
        Zebrik zebrik = new Zebrik();
        Vejce vejce = new Vejce();
        public void nactiMapu()
        {
            StreamReader sr = new StreamReader("../../../mapa.txt");
            this.sirka = int.Parse(sr.ReadLine());
            this.vyska = int.Parse(sr.ReadLine());
            this.pole = new char[vyska, sirka];

            for (int i = 0; i < vyska; i++)
            {
                string radek = sr.ReadLine();
                for (int j = 0; j < sirka; j++)
                {
                    char symbolPrvku = radek[j];
                    pole[i, j] = symbolPrvku;
                    switch (symbolPrvku)
                    {
                        case '.':
                            break;
                        case 'F':
                            Farmar farmar = new Farmar(j, i);
                            pohyblivePrvky.Add(farmar);
                            break;
                        case 'K':
                            Kure kure = new Kure(j, i);
                            pohyblivePrvky.Add(kure);
                            break;
                        case 'P':
                        case 'S':
                        case 'Z':
                        case 'V':
                            // možna budu potřebovat
                            break;
                        default:
                            break;

                    }
                }
            }
        }
        private void nakresli_obrazek(Graphics g, Bitmap obrazek, int x, int y, bool pohyblivy)
        {
            int odstupZhora = (int)(y * this.vyskaPrvku * zvetseni + volneMistoNahore);
            if (pohyblivy)
            {
                odstupZhora -= (int)(0.5 * obrazek.Height * zvetseni);
            }
            Rectangle rect = new Rectangle((int)(x * this.sirkaPrvku * zvetseni),
                odstupZhora, (int)(obrazek.Width * zvetseni),
                (int)(obrazek.Height * zvetseni));
            g.DrawImage(obrazek, rect, 0, 0,
                obrazek.Width, obrazek.Height, System.Drawing.GraphicsUnit.Pixel);
        }
        public void nakresliSe(Graphics g)
        {
            
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < sirka; j++)
                {
                    char symbolPrvku = pole[i, j];
                    switch (symbolPrvku)
                    {
                        case '.':
                            break;
                        case 'F':
                            foreach (PohyblivyPrvek po in pohyblivePrvky)
                            {
                                if (po.x == j && po.y == i)
                                {
                                    nakresli_obrazek(g, po.MujStatickyObrazek(), j, i, true);
                                    break;
                                }
                            }
                            break;
                        case 'K':
                            foreach (PohyblivyPrvek po in pohyblivePrvky)
                            {
                                if (po.x == j && po.y == i)
                                {
                                    nakresli_obrazek(g, po.MujStatickyObrazek(), j, i, true);
                                    break;
                                }
                            }
                            break;
                        case 'P':
                            nakresli_obrazek(g, podlaha.MujStatickyObrazek(), j, i, false);
                            break;
                        case 'S':
                            nakresli_obrazek(g, seminka.MujStatickyObrazek(), j, i, false);
                            break;
                        case 'Z':
                            nakresli_obrazek(g, zebrik.MujStatickyObrazek(), j, i, false);
                            break;
                        case 'V':
                            nakresli_obrazek(g, vejce.MujStatickyObrazek(), j, i, false);
                            break;
                        default:
                            break;

                    }
                }
            }
        }

    }
    class Hra
    {

    }
}
