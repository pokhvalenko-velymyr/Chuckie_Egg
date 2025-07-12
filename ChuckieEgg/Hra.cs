using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChuckieEgg
{
    enum StavyHry { menu, bezi, vyhra, prohra, ceka, dalsiUroven};
    abstract class Prvek
    {
        public abstract Bitmap MujStatickyObrazek();
        public int sirkaPostavy, vyskaPostavy;
        protected Bitmap mujObrazek;
    }

    abstract class PohyblivyPrvek : Prvek
    {
        public int x, sx;
        public int y, sy;
        public int posunX, posunY;
        protected double krok;
        protected Mapa mapa;
        public bool padam;
        protected string jmeno;
        protected int indexDynamickehoObrazku;
        protected Bitmap[] obrazkyVPravo;
        protected Bitmap[] obrazkyVLevo;
        public PohyblivyPrvek(Mapa mapa, int x, int y)
        {
            this.x = x;         // souřadnice nižší půlky prvku
            this.sx = x;
            this.y = y;
            this.sy = y;
            this.mapa = mapa;
        }
        public abstract string jakSeJmenuji();

        public abstract void presunSe(); // při přesunu, na mapě se pamatuje jenom nižší čast prvku
    }

    enum StisknutaSipka {zadna, doleva, nahoru, doprava, dolu, skok};

    class Farmar:PohyblivyPrvek
    {
        public Bitmap[] MojePohybliveObrazky = new Bitmap[4];
        private int skoci = 0;
        private int silaSkoku = 8;
        Bitmap obecnyObrazek;
        Bitmap padajiciObrazek;

        public Farmar(Mapa mapa, int x, int y):base(mapa,x,y) {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 32;
            this.posunX = 0;
            this.posunY = 0;
            this.krok = 1.0/8;    //krok musí být ve tvaru 1/2^n, kde n je přirozené číslo
            this.padam = false;
            this.jmeno = "Farmar";
            this.obrazkyVPravo = new Bitmap[]
            {
                new Bitmap("../../../obrazky/farmarPravo.png"),
                new Bitmap("../../../obrazky/farmarPravo1.png"),
                new Bitmap("../../../obrazky/farmarPravo2.png")
            };
            this.obrazkyVLevo = new Bitmap[]
            {
                new Bitmap("../../../obrazky/farmarLevo.png"),
                new Bitmap("../../../obrazky/farmarLevo1.png"),
                new Bitmap("../../../obrazky/farmarLevo2.png")
            };
            this.obecnyObrazek = new Bitmap("../../../obrazky/farmar.png");
            this.padajiciObrazek = new Bitmap("../../../obrazky/farmarPada.png");
            this.indexDynamickehoObrazku = 0;
        }
        public override Bitmap MujStatickyObrazek()
        {
            if (this.indexDynamickehoObrazku == 0)
            {
                return this.obecnyObrazek;
            }
            if (this.indexDynamickehoObrazku == 25)
            {
                return this.padajiciObrazek;
            }
            if (this.indexDynamickehoObrazku < 0)
            {
                return this.obrazkyVLevo[-1 * (this.indexDynamickehoObrazku + 1)];
            }

            return this.obrazkyVPravo[ this.indexDynamickehoObrazku - 1 ];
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
                    this.indexDynamickehoObrazku = 0;
                    break;
                case StisknutaSipka.doprava:
                    if (mapa.muzuTamJit(x + 1, y) || posunX < 0)
                    {
                        this.indexDynamickehoObrazku = (this.indexDynamickehoObrazku + 1) % 3 + 1;
                        int novyPosunX1 = posunX + (int)(mapa.sirkaPrvku * krok);
                        if (novyPosunX1 > mapa.sirkaPrvku / 2)
                        {
                            posunX = novyPosunX1 - mapa.sirkaPrvku;
                            ++x;
                        } else
                            posunX = novyPosunX1;
                    }
                    break;
                case StisknutaSipka.doleva:
                    this.indexDynamickehoObrazku = -1 * ((-1 * this.indexDynamickehoObrazku + 1) % 3) - 1;
                    if (mapa.muzuTamJit(x - 1, y) || posunX > 0)
                    {
                        int novyPosunX2 = posunX - (int)(mapa.sirkaPrvku * krok);
                        if (-1 * novyPosunX2 > mapa.sirkaPrvku / 2)
                        {
                            posunX = mapa.sirkaPrvku + novyPosunX2; //!!! + posunX, because posunX is negative
                            --x;
                        }
                        else
                            posunX = novyPosunX2;
                    }
                    break;
                case StisknutaSipka.nahoru:
                    this.indexDynamickehoObrazku = 0;
                    if ((mapa.jeZebric(y, x) || mapa.jeZebric(y - 1, x)) && mapa.muzuTamJit(x, y - 1)) // toto by neměl uplně řešit
                    {
                        int novyPosunY = posunY - (int)(mapa.sirkaPrvku * krok);// šiřka prvku, so it moves with the same speed
                        if (-1 * novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            posunY = mapa.vyskaPrvku + novyPosunY;
                            --y;
                        } else
                        {
                            posunY = novyPosunY;
                        }
                    }
                    break;
                case StisknutaSipka.dolu:
                    this.indexDynamickehoObrazku = 0;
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
                mapa.kontrolaPadani(this.x, this.y);
                this.indexDynamickehoObrazku = 25;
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
        private char[] kamChodim = {'>', '<', '^', 'v'};    // kuře je vždy v pohybu
        private char kamJdu;
        public Kure(Mapa mapa, int x, int y) : base(mapa, x, y) {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 32;
            this.jmeno = "Slepice";
            this.kamAsiPujdu(x, y);
            this.posunX = 0;
            this.posunY = 0;
            this.krok = 1.0 / 16;    //krok musí být ve tvaru 1/2^n, kde n je přirozené číslo
            this.padam = false;
            this.obrazkyVPravo = new Bitmap[]
            {
                new Bitmap("../../../obrazky/kurePravo.png"),
                new Bitmap("../../../obrazky/kurePravo1.png"),
                new Bitmap("../../../obrazky/kurePravo2.png")
            };
            this.obrazkyVLevo = new Bitmap[]
            {
                new Bitmap("../../../obrazky/kureLevo.png"),
                new Bitmap("../../../obrazky/kureLevo1.png"),
                new Bitmap("../../../obrazky/kureLevo2.png")
            };
            this.indexDynamickehoObrazku = -1;
        }

        public override Bitmap MujStatickyObrazek()
        {
            //Bitmap bmp = new Bitmap("obrazky/kure.png");
            if (this.indexDynamickehoObrazku < 0)
            {
                return this.obrazkyVLevo[-1 * (this.indexDynamickehoObrazku + 1)]; // +1, protože 0 patři obrazku vpravo
            }
            return this.obrazkyVPravo[this.indexDynamickehoObrazku];
        }
        public override string jakSeJmenuji()   // v budoucnu je lze využít k rozlišování slepic.
        {
            return this.jmeno;
        }
        private List<char> kamMuzuJit(int x, int y)
        {
            List<char> moznosti = new List<char>();
            if (mapa.kureMuzeTamJitHorizontalne(x + 1, y)) // pro x +1 vpravo, -1 vlevo, pro y +1 dolu, -1 vhoru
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
            if (mapa.kureMuzeTamJitVertikalne(x, y + 1))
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
                        this.indexDynamickehoObrazku = (this.indexDynamickehoObrazku + 1) % 3;
                        int novyPosunX1 = posunX + (int)(mapa.sirkaPrvku * krok);
                        if (posunY > 0)
                        {
                            posunY -= (int)(mapa.sirkaPrvku * krok);
                        } else if (posunY < 0)
                        {
                            posunY += (int)(mapa.sirkaPrvku * krok);
                        }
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
                        this.indexDynamickehoObrazku = -1 * ((-1 * this.indexDynamickehoObrazku + 1) % 3 + 1);
                        int novyPosunX2 = posunX - (int)(mapa.sirkaPrvku * krok);
                        if (posunY > 0)
                        {
                            posunY -= (int)(mapa.sirkaPrvku * krok);
                        }
                        else if (posunY < 0)
                        {
                            posunY += (int)(mapa.sirkaPrvku * krok);
                        }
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
                        if (posunX > 0)
                        {
                            posunX -= (int)(mapa.sirkaPrvku * krok);
                        }
                        else if (posunX < 0)
                        {
                            posunX += (int)(mapa.sirkaPrvku * krok);
                        }
                        if (-1 * novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            posunY = mapa.vyskaPrvku + novyPosunY;
                            --y;
                            hasMoved = true;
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
                        if (posunX > 0)
                        {
                            posunX -= (int)(mapa.sirkaPrvku * krok);
                        }
                        else if (posunX < 0)
                        {
                            posunX += (int)(mapa.sirkaPrvku * krok);
                        }
                        if (novyPosunY > mapa.vyskaPrvku / 2)
                        {
                            posunY = novyPosunY - mapa.vyskaPrvku;
                            ++y;
                            hasMoved = true;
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
                if(mapa.jeZebric(y, x) && hasMoved) //posunX == 0 chybi
                {
                    if (this.kamMuzuJit(x, y).Count >= 3)
                    {
                        this.kamAsiPujdu(x, y);
                    }
                }
                mapa.udelejInterakci(y, x, this);   //staticke prvky
            }
        }
    }

    // Tyto třídy se liší pouze obrázkem. 
    //Nejsou public, protože by to způsobovalo problémy při rozšiřování Prvek na PohyblivýPrvek.
    class Podlaha : Prvek
    {
        public Podlaha()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
            this.mujObrazek = new Bitmap("../../../obrazky/podlaha16.png");
        }
        public override Bitmap MujStatickyObrazek()
        {
            return mujObrazek;
        }
    }
    class Zebrik:Prvek
    {
        public Zebrik()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
            this.mujObrazek = new Bitmap("../../../obrazky/zebrik16.png");
        }
        public override Bitmap MujStatickyObrazek()
        {
            return mujObrazek;
        }
    }
    class Vejce:Prvek
    {
        public Vejce()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
            this.mujObrazek = new Bitmap("../../../obrazky/vejce16.png");
        }
        public override Bitmap MujStatickyObrazek()
        {
            return mujObrazek;
        }
    }
    class Seminka:Prvek
    {
        public Seminka()
        {
            this.sirkaPostavy = 32;
            this.vyskaPostavy = 16;
            this.mujObrazek = new Bitmap("../../../obrazky/seminka16.png");
        }
        public override Bitmap MujStatickyObrazek()
        {
            return mujObrazek;
        }
    }

    class Mapa
    {
        int vyska, sirka;
        int vyskaOkna, sirkaOkna;
        public int vyskaPrvku = 16, sirkaPrvku = 32;
        double zvetseni = 1.5;
        int volneMistoNahore;
        int volneMistoZleva;
        char[,] pole;
        StreamReader sr;
        Form form;
        Hra hra;

        public List<PohyblivyPrvek> pohyblivePrvky = new List<PohyblivyPrvek>();

        Podlaha podlaha = new Podlaha();
        Seminka seminka = new Seminka();
        Zebrik zebrik = new Zebrik();
        Vejce vejce = new Vejce();
        public int pocetVejec = 0;
        public StisknutaSipka stisknutaSipka;

        public Mapa(Form form, Hra hra, int sirkaOkna, int vyskaOkna)
        {
            this.hra = hra;
            this.form = form;
            this.sirkaOkna = sirkaOkna;
            this.vyskaOkna = vyskaOkna;
            this.sr = new StreamReader("../../../mapa.txt");
            this.stisknutaSipka = StisknutaSipka.zadna;
        }
        public void aktualizujVelikostOkna()
        {
            int novaSirka = this.form.ClientSize.Width;
            int novaVyska = this.form.ClientSize.Height;
            if (this.sirkaOkna != novaSirka && this.vyskaOkna != novaVyska)
            {
                this.sirkaOkna = novaSirka;
                this.vyskaOkna = novaVyska;
                spoctiOdstupy();
            }
        }
        public void vynulujMapu()
        {

            this.sr.Close();
            this.sr = new StreamReader("../../../mapa.txt");
            pohyblivePrvky = new List<PohyblivyPrvek>();
            this.pocetVejec = 0;
            nactiMapu();
        }
        public void posunPohyblivePrvkyZpet()
        {
            foreach (PohyblivyPrvek po in pohyblivePrvky)
            {
                po.x = po.sx;
                po.y = po.sy;
            }
        }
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
        public bool kontrolaPadani(int x, int y)
        {
            if (y == vyska - 2 && jeVolno(y, x) && jeVolno(vyska - 1, x))
            {
                hra.odectiZivotARestartuj();
                return true;
            }
            return false;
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
                if (prvek == 'V')       // šlo by použit switch, ale zatím není potřeba
                {
                    --this.pocetVejec;
                }
                if (prvek == 'V' || prvek == 'S')
                {
                    pole[y, x] = '.';
                }
                hra.zmenaBodu(prvek);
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
                if (po1.x == po2.x && po1.y == po2.y && po1.jakSeJmenuji() != po2.jakSeJmenuji()) // lepší implementaci by bylo rozlišovat farmaře a slepic
                {
                    //kuře ho snědla
                    hra.odectiZivotARestartuj();
                    break;
                }
            }
        }
        private void prejdiNaNovyUroven()
        {
            if (hra.prechodDalNeboVyhra())
            {
                this.pohyblivePrvky = new List<PohyblivyPrvek>();
                this.nactiMapu();
            }
        }
        private void spoctiOdstupy()
        {
            int minVolneMisto = 100;
            while (vyskaOkna - vyska * vyskaPrvku * zvetseni > minVolneMisto
                && sirkaOkna - sirka * sirkaPrvku * zvetseni > minVolneMisto)
            {
                zvetseni += 0.5;    // postupuje po krocích 0.5, ale klidně může i po 0.125
            }
            
            while (vyskaOkna - vyska * vyskaPrvku * zvetseni < minVolneMisto
                && sirkaOkna - sirka * sirkaPrvku * zvetseni < minVolneMisto && zvetseni > 1)
            {
                zvetseni -= 0.5;
            }

            this.volneMistoNahore = (int)((vyskaOkna - sirka * vyskaPrvku * zvetseni) / 2);
            this.volneMistoZleva = (int)((sirkaOkna - sirka * sirkaPrvku * zvetseni) / 2);
        }
        public void nactiMapu()
        {
            List<int[]> kurata = new List<int[]>();
            this.sirka = int.Parse(sr.ReadLine());
            this.vyska = int.Parse(sr.ReadLine());
            spoctiOdstupy();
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
                        case 'F':   // Pohyblivé prvky se zobrází po vymalování všech statických a v poli nejsou
                                    //protože potom by se muselo rozlišovat jestli kuře stojí na žebřiku, nebo na vejci...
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
                            pole[i, j] = symbolPrvku;
                            break;
                        case 'V':
                            ++this.pocetVejec;
                            pole[i, j] = symbolPrvku;
                            break;
                        default:
                            break;

                    }
                }
            }
            foreach (int[] souradnice in kurata)
            {
                Kure kure = new Kure(this, souradnice[0], souradnice[1]); // vztvaři se jenom teď, protože musí vědět,
                    // jestli mají podlahu vedle sebe, při načitání mapy, podlaha se načte až po slepici, a ta nepůjde nikam
                pohyblivePrvky.Add(kure);
            }
        }
        private void nakresliObrazek(Graphics g, Bitmap obrazek, int x, int y)
        {
            int odstupZhora = (int)(y * this.vyskaPrvku * zvetseni + volneMistoNahore);
            int odstupZleva = (int)(x * this.sirkaPrvku * zvetseni) + volneMistoZleva;
            Rectangle rect = new Rectangle(odstupZleva, odstupZhora,
                (int)(obrazek.Width * zvetseni), (int)(obrazek.Height * zvetseni)) ;
            g.DrawImage(obrazek, rect, 0, 0,
                obrazek.Width, obrazek.Height, System.Drawing.GraphicsUnit.Pixel);
        }
        private void nakresliObrazek(Graphics g, Bitmap obrazek, int x, int y, PohyblivyPrvek po)
        {
            // Pohyblive prvky mají posun, aby animace byla jemnější
            int odstupZhora = (int)((y * this.vyskaPrvku + po.posunY) * zvetseni)
                - (int)(0.5 * obrazek.Height * zvetseni) + volneMistoNahore;
            // celý obrazek je při vymalování posunutý nahoru o 16 px "-(int)(0.5 * obrazek.Height * zvetseni)"
            int odstupZleva = (int)((x * this.sirkaPrvku + po.posunX) * zvetseni) + volneMistoZleva;

            Rectangle rect = new Rectangle(odstupZleva, odstupZhora,
                (int)(obrazek.Width * zvetseni), (int)(obrazek.Height * zvetseni));
            g.DrawImage(obrazek, rect, 0, 0,
                obrazek.Width, obrazek.Height, System.Drawing.GraphicsUnit.Pixel);
        }
        public void nakresliSe(Graphics g)
        {

            //Bitmap pozadi = new Bitmap("../../../obrazky/pozadi.jpg");
            //Rectangle rect = new Rectangle(0, this.volneMistoNahore, (int)(sirka * sirkaPrvku * zvetseni),
            //    (int)(vyska * vyskaPrvku * zvetseni));
            //g.DrawImage(pozadi, rect, 0, 0, pozadi.Width, pozadi.Height, System.Drawing.GraphicsUnit.Pixel);

            // Při vykreslování pozadí se program přetíží.
            aktualizujVelikostOkna();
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
            if (this.pocetVejec == 0)
            {
                prejdiNaNovyUroven();
            }
        }
    }
    class Hra
    {
        private int maxZivotu = 10;
        private int maxUroven = 3;
        public int uroven = 1;
        public int body = 0;
        public StavyHry stavHry = StavyHry.menu;
        public int zbyvaZivotu;
        public Hra()
        {
            StreamReader nastaveni_hry = new StreamReader("../../../nastaveni_hry.txt");
            this.maxUroven = int.Parse(nastaveni_hry.ReadLine());
            this.maxZivotu = int.Parse(nastaveni_hry.ReadLine());
            nastaveni_hry.Close();
            this.zbyvaZivotu = this.maxZivotu;
        }
        public bool prechodDalNeboVyhra()
        {
            ++this.uroven;
            if (uroven <= maxUroven)
            {
                this.stavHry = StavyHry.dalsiUroven;
                return true;
            }
            stavHry = StavyHry.vyhra;
            return false;
        }
        public void odectiZivotARestartuj()
        {
            --this.zbyvaZivotu;
            stavHry = StavyHry.ceka;
            if (this.zbyvaZivotu <= 0)
            {
                this.stavHry = StavyHry.prohra;
            }
        }
        public void zmenaBodu(char co)
        {
            switch (co)
            {
                case 'V':
                    this.body += 150;
                    break;
                case 'S':
                    this.body += 100;
                    break;
            }
        }

        public void vynulujHru()
        {
            this.body = 0;
            this.zbyvaZivotu = maxZivotu;
            this.uroven = 1;
        }
    }
}
