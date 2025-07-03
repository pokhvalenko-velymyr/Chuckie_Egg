using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChuckieEgg
{
    abstract class Prvek
    {
        public abstract Bitmap MujStatickyObrazek();
        public int sirkaPostavy, vyskaPostavy;
    }

    abstract class PohyblivyPrvek : Prvek
    {
        //public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        public int x;
        public int y;
        public int posunX, posunY;
        protected double krok;
        protected Mapa mapa;
        public bool naZebriku;  // maybe later
        public bool padam;
        protected string jmeno;
        public PohyblivyPrvek(Mapa mapa, int x, int y)
        {
            this.x = x;
            this.y = y;
            this.mapa = mapa;
        }
        public abstract string jakSeJmenuji();

        //private enum Smery { kuHraci, odHrace, vpravo, vlevo };
        //private Smery smer = Smery.kuHraci;

        public abstract void presunSe();
    }

    enum StisknutaSipka {zadna, doleva, nahoru, doprava, dolu, skok};

    class Farmar:PohyblivyPrvek
    {
        public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        private int skoci = 0;
        private int silaSkoku = 4;

        public Farmar(Mapa mapa, int x, int y):base(mapa,x,y) {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 32;
            this.posunX = 0;
            this.posunY = 0;
            this.krok = 1.0/4;    //krok musí být ve tvaru 1/2^n, kde n je přirozené číslo
            this.naZebriku = false;
            this.padam = false;
            this.jmeno = "Farmar";
    }
        private enum Smery {dohrace, doleva, odhrace, doprava};
        private Smery smer = Smery.dohrace;
        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/farmar.png");
            return new Bitmap("../../../obrazky/farmar.png");
        }
        public override string jakSeJmenuji()
        {
            return this.jmeno;
        }
        public override void presunSe()
        {
            switch (mapa.stisknutaSipka)
            {
                case StisknutaSipka.zadna:
                    break;
                case StisknutaSipka.doprava:
                    if (mapa.muzuTamJit(x + 1, y) || posunX < 0)
                    {
                        int novyPosunX1 = posunX + (int)(mapa.sirkaPrvku * krok);

                        if (novyPosunX1 > mapa.sirkaPrvku / 2)
                        {
                            posunX = novyPosunX1 - mapa.sirkaPrvku;
                            //mapa.posunMe(this, 1, 0);
                            ++x;
                        } else
                            posunX = novyPosunX1;
                    }
                    break;
                case StisknutaSipka.doleva:
                    if (mapa.muzuTamJit(x - 1, y) || posunX > 0)
                    {
                        int novyPosunX2 = posunX - (int)(mapa.sirkaPrvku * krok);
                        if (-1 * novyPosunX2 > mapa.sirkaPrvku / 2)
                        {
                            posunX = mapa.sirkaPrvku + novyPosunX2; //!!! + posunX, because posunX is negative
                            //mapa.posunMe(this, -1, 0);
                            --x;
                        }
                        else
                            posunX = novyPosunX2;
                    }
                    break;
                case StisknutaSipka.nahoru: //nedari se vylezt nahoru(
                    if ((mapa.jeZebric(y, x) || mapa.jeZebric(y - 1, x)) && mapa.muzuTamJit(x, y - 1)) // toto by neměl uplně řešit
                    {
                        int novyPosunY = posunY - (int)(mapa.sirkaPrvku * krok);// šiřka prvku, so it moves with the same speed
                        if (-1 * novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            posunY = mapa.vyskaPrvku + novyPosunY;
                            //mapa.posunMe(this, 0, -1);
                            --y;
                        } else
                        {
                            posunY = novyPosunY;
                        }
                    }
                    break;
                case StisknutaSipka.dolu:
                    if ((mapa.jeZebric(y, x) || mapa.jeZebric(y + 1, x)) && mapa.muzuTamJit(x, y + 1))
                    {
                        int novyPosunY = posunY + (int)(mapa.sirkaPrvku * krok);   // šiřka prvku, so it moves with the same speed
                        if (novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            posunY = novyPosunY - mapa.vyskaPrvku;
                            //mapa.posunMe(this, 0, 1);
                            ++y;
                        } else
                        {
                            posunY = novyPosunY;
                        }
                    }
                    break;
                case StisknutaSipka.skok:
                    if (mapa.jePodlaha(y + 1, x))
                    {
                        this.skoci = this.silaSkoku;
                    }
                    break;
            }

            if (((!(mapa.jePodlaha(y + 1, x) || mapa.jeZebric(y + 1, x)) && 
                (mapa.muzuTamJit(x, y + 1) || posunY < 0)) ||
                (mapa.jeVolno(y, x) && posunY < 0)) && this.skoci <= 0)
            {
                int novyPosunY = posunY + (int)(mapa.sirkaPrvku * krok);   // šiřka prvku, so it moves with the same speed
                if (novyPosunY > mapa.vyskaPrvku / 2)
                {
                    posunY = novyPosunY - mapa.vyskaPrvku;
                    ++y;
                }
                else
                {
                    posunY = novyPosunY;
                }
            }
            else padam = false;

            if (this.skoci != 0)
            {
                if (mapa.muzuTamJit(x, y - 1))
                {
                     int novyPosunY = posunY - (int)(mapa.sirkaPrvku * krok);   // šiřka prvku, so it moves with the same speed
                    if (-1 * novyPosunY > mapa.vyskaPrvku / 2)
                    {
                        posunY = novyPosunY + mapa.vyskaPrvku;
                        --y;
                    }
                    else
                    {
                        posunY = novyPosunY;
                    }
                    --this.skoci;
                }
                else skoci = 0;
            }

            if (!mapa.jeVolno(y, x))
            {
                mapa.udelejInterakci(y, x, this);
            }
            mapa.kontrolaInterakci(y, x, this);
        }
    }

    class Kure : PohyblivyPrvek {
        public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        private enum Smery { kuHraci, odHrace, vpravo, vlevo };
        private Smery smer = Smery.kuHraci;
        private char[] kamChodim = {'>', '<', '^', 'v'};
        private char kamJdu;
        public Kure(Mapa mapa, int x, int y) : base(mapa, x, y) {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 32;
            this.jmeno = "Slepice";
            this.kamAsiPujdu(x, y);
            this.posunX = 0;
            this.posunY = 0;
            this.krok = 1.0 / 8;    //krok musí být ve tvaru 1/2^n, kde n je přirozené číslo
            this.padam = false;
        }

        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/kure.png");
            return new Bitmap("../../../obrazky/kure.png");
        }
        public override string jakSeJmenuji()
        {
            return this.jmeno;
        }
        private List<char> kamMuzuJit(int x, int y)
        {
            List<char> moznosti = new List<char>();
            if (mapa.kureMuzeTamJitHorizontalne(x + 1, y))
            {
                moznosti.Add('>');
            }
            if (mapa.kureMuzeTamJitHorizontalne(x - 1, y))
            {
                moznosti.Add('<');
            }
            if (mapa.kureMuzeTamJitVertikalne(x, y - 1))
            {
                moznosti.Add('^');
            }
            if (mapa.kureMuzeTamJitVertikalne(x, y + 1)) // definetly wrong 20 !!!
            {
                moznosti.Add('v');
            }
            return moznosti;
        }
        public void kamAsiPujdu(int x, int y)
        {
            List<char> moznosti = kamMuzuJit(x, y);
            if (moznosti.Count == 0)
            {
                this.kamJdu = '_'; // asi je něco špatně
                return;
            }
            Random rand = new Random();
            int vyber = rand.Next(0, moznosti.Count);
            this.kamJdu = moznosti[vyber];
        }
        public override void presunSe()
        {
            bool hasMoved = false;
            switch (kamJdu)
            {
                case '_':
                    break;
                case '>':
                    if (mapa.kureMuzeTamJitHorizontalne(x + 1, y) || posunX < 0)
                    {
                        int novyPosunX1 = posunX + (int)(mapa.sirkaPrvku * krok);

                        if (novyPosunX1 > mapa.sirkaPrvku / 2)
                        {
                            posunX = novyPosunX1 - mapa.sirkaPrvku;
                            ++x;
                            hasMoved = true;
                        }
                        else
                            posunX = novyPosunX1;
                    } else
                    {
                        this.kamAsiPujdu(x, y);
                    }
                        break;
                case '<':
                    if (mapa.kureMuzeTamJitHorizontalne(x - 1, y) || posunX > 0)
                    {
                        int novyPosunX2 = posunX - (int)(mapa.sirkaPrvku * krok);
                        if (-1 * novyPosunX2 > mapa.sirkaPrvku / 2)
                        {
                            posunX = mapa.sirkaPrvku + novyPosunX2; //!!! + posunX, because posunX is negative
                            --x;
                            hasMoved = true;
                        }
                        else
                            posunX = novyPosunX2;
                    } else
                    {
                        this.kamAsiPujdu(x, y);
                    }
                    break;
                case '^':
                    if ((mapa.jeZebric(y, x) || mapa.jeZebric(y - 1, x)) && mapa.kureMuzeTamJitVertikalne(x, y - 1)) // toto by neměl uplně řešit
                    {
                        int novyPosunY = posunY - (int)(mapa.sirkaPrvku * krok);// šiřka prvku, so it moves with the same speed
                        if (-1 * novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            //if (mapa.muzuTamPrestoupit(x, y - 1))
                            //{
                            posunY = mapa.vyskaPrvku + novyPosunY;
                            //mapa.posunMe(this, 0, -1);
                            --y;
                            hasMoved = true;
                            //}
                        }
                        else
                        {
                            posunY = novyPosunY;
                        }
                    } else
                    {
                        this.kamAsiPujdu(x, y);
                    }
                    break;
                case 'v':
                    if ((mapa.jeZebric(y, x) || mapa.jeZebric(y + 1, x)) && mapa.kureMuzeTamJitVertikalne(x, y + 1))
                    {
                        int novyPosunY = posunY + (int)(mapa.sirkaPrvku * krok);   // šiřka prvku, so it moves with the same speed
                        if (novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            //if (mapa.muzuTamPrestoupit(x, y + 1))
                            //{
                            posunY = novyPosunY - mapa.vyskaPrvku;
                            //mapa.posunMe(this, 0, 1);
                            ++y;
                            hasMoved = true;
                            //}
                        }
                        else
                        {
                            posunY = novyPosunY;
                        }
                    } else
                    {
                        this.kamAsiPujdu(x, y);
                    }
                    break;
            }

            if (!mapa.jeVolno(y, x))
            {
                if(mapa.jeZebric(y, x) && hasMoved)
                {
                    if (this.kamMuzuJit(x, y).Count >= 3)
                    {
                        this.kamAsiPujdu(x, y);
                    }
                }
                mapa.udelejInterakci(y, x, this);   //staticke prvky
            }
            mapa.kontrolaInterakci(y, x, this);     //pohyblive prvky
        }
    }

    class Podlaha : Prvek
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
    class Zebrik:Prvek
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
    class Vejce:Prvek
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
    class Seminka:Prvek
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
        public int vyskaPrvku = 16, sirkaPrvku = 32;
        double zvetseni = 1.5;
        int volneMistoNahore = 32 * 3;
        char[,] pole;
        public StisknutaSipka stisknutaSipka;

        public List<PohyblivyPrvek> pohyblivePrvky = new List<PohyblivyPrvek>();

        Podlaha podlaha = new Podlaha();
        Seminka seminka = new Seminka();
        Zebrik zebrik = new Zebrik();
        Vejce vejce = new Vejce();

        public bool jeVolno(int y, int x)
        {
            return pole[y, x] == '.';
        }
        public bool jeZebric(int y, int x)
        {
            return pole[y, x] == 'Z';
        }
        public bool jeVejce(int y, int x)
        {
            return pole[y, x] == 'V';
        }
        public bool jeSeminka(int y, int x)
        {
            return pole[y, x] == 'S';
        }
        public bool jeKure(int y, int x)
        {
            return pole[y, x] == 'K';
        }
        public bool jePodlaha(int y, int x)
        {
            return pole[y, x] == 'P';
        }
        public bool muzuTamJit(int x, int y)
        {
            return (x >= 0 && x < sirka && y >= 0 && y < vyska) && !jePodlaha(y, x);
        }
        public bool kureMuzeTamJitHorizontalne(int x, int y)
        {
            return (x >= 0 && x < sirka && y >= 0 && y < vyska)
                && !jePodlaha(y, x) && (jePodlaha(y + 1, x) || jeZebric(y + 1, x));
        }
        public bool kureMuzeTamJitVertikalne(int x, int y)
        {
            return (x >= 0 && x < sirka && y >= 0 && y < vyska)
                && !jePodlaha(y, x) && jeZebric(y, x);
        }
        public void udelejInterakci(int y, int x, PohyblivyPrvek po)
        {
            char prvek = pole[y, x];
            if (po.jakSeJmenuji() == "Farmar")
            {
                switch (prvek)
                {
                    case 'V':
                        // cool
                        pole[y, x] = '.';
                        break;
                    case 'S':
                        // cool
                        pole[y, x] = '.';
                        break;
                }
            }else if(po.jakSeJmenuji() == "Slepice")
            {
                switch (prvek)
                {
                    case 'S':
                        // ukradli body
                        pole[y, x] = '.';
                        break;
                }

            }
        }
        public void kontrolaInterakci(int y, int x, PohyblivyPrvek po1)
        {
            foreach (PohyblivyPrvek po2 in pohyblivePrvky)
            {
                if (po1.x == po2.x && po1.y == po2.y && po1.jakSeJmenuji() != po2.jakSeJmenuji())
                {
                    //kuře ho snědla
                    pole[y, x] = 'S'; //zatim tak
                    break;
                }
            }
        }
        //public void posunMe(PohyblivyPrvek po, int x, int y)
        //{
        //    char prvek = pole[po.y, po.x];
        //    po.naZebriku = false;
        //    char naCoSeZmeni = '.';
        //    if (jeVolno(po.y + y, po.x + x))
        //    {
        //        naCoSeZmeni = 'F';
        //    }
        //    else if (jeZebric(po.y + y, po.x + x)) {
        //        naCoSeZmeni = '&';
        //        po.naZebriku = true;
        //    }
        //    else if (jeVejce(po.y + y, po.x + x))
        //    {
        //        //++pocetVejec; aktualizujBody();
        //        naCoSeZmeni = 'F';
        //    } else if (jeSeminka(po.y + y, po.x + x))
        //    {
        //        naCoSeZmeni = 'F';
        //    } else if (jeKure(po.y + y, po.x + x))
        //    {
        //        // trochu jiná logika tady
        //        pole[po.y + y, po.x + x] = 'S';
        //    }

        //    // co se musí stat s předchozím poličkem
        //    if (prvek == 'F')
        //    {
        //        pole[po.y, po.x] = '.';
        //    }
        //    else if (prvek == '&')
        //    {
        //        pole[po.y, po.x] = 'Z';
        //    }

        //    pole[po.y + y, po.x + x] = naCoSeZmeni;

        //    //MessageBox.Show("Problem");
        //    // padání
        //    if (jeVolno(po.y + 1, po.x + x)) // not po.y + y + 1
        //    {
        //        po.padam = true;
        //    } else
        //    {
        //        po.padam = false;
        //    }
        //}
        public void nactiMapu()
        {
            StreamReader sr = new StreamReader("../../../mapa.txt");
            List<int[]> kurata = new List<int[]>();
            this.sirka = int.Parse(sr.ReadLine());
            this.vyska = int.Parse(sr.ReadLine());
            this.pole = new char[vyska, sirka];

            for (int i = 0; i < vyska; i++)
            {
                string radek = sr.ReadLine();
                for (int j = 0; j < sirka; j++)
                {
                    char symbolPrvku = radek[j];
                    switch (symbolPrvku)
                    {
                        case '.':
                            pole[i, j] = symbolPrvku;
                            break;
                        case 'F':
                            Farmar farmar = new Farmar(this, j, i);
                            pohyblivePrvky.Add(farmar);
                            pole[i, j] = '.';
                            break;
                        case 'K':
                            int[] souradnice = { j, i };
                            kurata.Add(souradnice);
                            pole[i, j] = '.';
                            break;
                        case 'P':
                        case 'S':
                        case 'Z':
                        case 'V':
                            pole[i, j] = symbolPrvku;
                            break;
                        default:
                            break;

                    }
                }
            }
            foreach (int[] souradnice in kurata)
            {
                Kure kure = new Kure(this, souradnice[0], souradnice[1]);
                pohyblivePrvky.Add(kure);
            }
        }
        private void nakresliObrazek(Graphics g, Bitmap obrazek, int x, int y)
        {
            int odstupZhora = (int)(y * this.vyskaPrvku * zvetseni + volneMistoNahore);
            int odstupZleva = (int)(x * this.sirkaPrvku * zvetseni);
            Rectangle rect = new Rectangle(odstupZleva, odstupZhora,
                (int)(obrazek.Width * zvetseni), (int)(obrazek.Height * zvetseni));
            g.DrawImage(obrazek, rect, 0, 0,
                obrazek.Width, obrazek.Height, System.Drawing.GraphicsUnit.Pixel);
        }
        private void nakresliObrazek(Graphics g, Bitmap obrazek, int x, int y, PohyblivyPrvek po)
        {
            int odstupZhora = (int)((y * this.vyskaPrvku + po.posunY) * zvetseni) + volneMistoNahore
                - (int)(0.5 * obrazek.Height * zvetseni);
            int odstupZleva = (int)((x * this.sirkaPrvku + po.posunX) * zvetseni);

            Rectangle rect = new Rectangle(odstupZleva, odstupZhora,
                (int)(obrazek.Width * zvetseni), (int)(obrazek.Height * zvetseni));
            g.DrawImage(obrazek, rect, 0, 0,
                obrazek.Width, obrazek.Height, System.Drawing.GraphicsUnit.Pixel);
        }
        public void nakresliSe(Graphics g)
        {
            for (int i = 0; i < vyska; i++)
                for (int j = 0; j < sirka; j++)
                {
                    char symbolPrvku = pole[i, j];
                    switch (symbolPrvku)
                    {
                        case '.':
                            break;
                        case 'P':
                            nakresliObrazek(g, podlaha.MujStatickyObrazek(), j, i);
                            break;
                        case 'S':
                            nakresliObrazek(g, seminka.MujStatickyObrazek(), j, i);
                            break;
                        case 'Z':
                            nakresliObrazek(g, zebrik.MujStatickyObrazek(), j, i);
                            break;
                        case 'V':
                            nakresliObrazek(g, vejce.MujStatickyObrazek(), j, i);
                            break;
                        default:
                            break;

                    }
                }

            foreach (PohyblivyPrvek po in pohyblivePrvky)
            {
                nakresliObrazek(g, po.MujStatickyObrazek(), po.x, po.y, po);
            }
        }
        public void pohniVsemiPrvky(StisknutaSipka stisknutaSipka)
        {
            this.stisknutaSipka = stisknutaSipka;
            foreach (PohyblivyPrvek po in pohyblivePrvky)
            {
                po.presunSe();
            }
        }

    }
    class Hra
    {

    }
}
