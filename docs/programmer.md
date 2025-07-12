# Programátorská dokumentace

Program je rozdělen do dvou souborů: „Hra.cs“ a „Form1.cs“. Oba jsou součástí stejného namespace "Chuckie Egg".

Důležitá poznámka: velikost zobrazených prvků lze měnit pomocí hodnoty Mapa.zvetseni (po odstranění metody spoctiOdstupy), obrázek je vycentrován v závislosti na volné ploše.

## Form1.cs
Hlavním úkolem je reagovat na změny stavu hry a hodnot a podle toho skrývat, zobrazovat nebo měnit prvky okna.

```zmenaStavuHry```: skryje nebo zobrazí příslušnou část hry na obrazovce a také pozastaví nebo spustí "TimerHry".

```TimerHry_Tick```: každých 100 milisekund, v závislosti na stavu hry, který získal jako výsledek procesů ve třídě „Mapa“, požádá program, aby se překreslil a třída „Mapa“ přesunula jednotlivé objekty.

```ProcessCmdKey a Form1_KeyUp```: Jsou zodpovědné za zachycení stisků kláves a uvolnění.

```Form1_Paint```: Vyplní celý kreslicí prostor barvou na pozadí a zavolá metodu třídy „Mapa“ pro kreslení objektů.

```zaradVysledkyDoSouboru```: Metoda zapíše název a výsledky do správného umístění v souboru *vysledky.txt*. Za tímto účelem bude svazek souboru načítán řádek po řádku, dokud nebude nalezen řádek s horším výsledkem, než je nový, a soubor bude přepsán do nového souboru vysledky0.txt. Rozhodl jsem se jej zachovat, protože pomocný soubor může být užitečný pro záznam dalších dat.

## Hra.cs
Hlavním úkolem je logika pohybu objektů ve hře a jejich zobrazení na obrazovce.
Pro mechaniku pohyblivých prvků existují dvě abstraktní třídy, ```Prvek``` a ```PohyblivyPrvek```.
K umístění prvků v okně a k ovládání interakcí prvků a průběhu hry slouží třída ```Mapa```.

### ```Prvek: Podlaha, Seminka, Zebrik, Vejce```;
### ```PohyblivyPrvek: Farmar, Kure```;
Hlavní funkce Farmáře a Kuře jsou změna obrazce, který se má na mapě vykreslit, a jejich přesun.

Výsledný obrázek vrátí metoda ```MujStatickyObrazek```. Tato metoda vybere obrázek na základě indexu, který odpovídá aktuálnímu pohybu.
Metoda ```presunMe``` je zodpovědná za přesun objektu. Určí směr pohybu na základě stavu objektu. Také pomocí metod třídy „Mapa“ určí, zda je pohyb v daném směru povolen. Mění také index obrazu.

Hlavní rozdíl mezi Kuřetem a Farmářem je ten, že Farmář se pohybuje stisknutím kláves, zatímco Kuře si vybírá pohyb náhodně, pokud je možné se pohybovat třemi nebo více směry, (Používá metody ```kamMuzuJit``` a ```kamAsiPujdu```).

## ```Mapa```:

Mapa obsahuje dvourozměrné pole *„pole“*, které obsahuje umístění nestatických prvků, a také pole *„pohyblivePrvky“*, které uchovává všechny pohyblivé Prvky hry.

Nejdůležitější metody jsou:

```vynulujMapu```: vrátí mapu do původního stavu

```muzuTamJit```: zjistí, zda není v místě, kam se farmář chystá,  podlaha, nebo zda nejde za hranice mapy.

```kontrolaPadani```: kontroluje, zda farmář spadl mimo mapu.

```kureMuzeTamJitHorizontalne```: kontroluje, zda se kuře může pohybovat vodorovně na zadané souřadnice.

```kureMuzeTamJitVertikalne```: kontroluje, zda se kuře může pohybovat vertikálně na zadané souřadnice.

```udelejInterakci```: zařídí interakci kuře nebo farmáře s vejcem a zrním, zavolá metodu třidy Hra ```zmenaBodu```.

```kontrolaInterakci```: zkontroluje, zda se kuře setkalo s farmářem.

```prejdiNaNovyUroven```: změní mapu úrovňe na další, pokud ```prechodDalNeboVyhra``` vrati true.

```spoctiOdstupy```: Tato metoda zjistí velikost okna (při každé změně jeho velikosti pomocí metody ```aktualizujVelikostOkna```). Vypočítá, o kolik lze zvětšit prvky v krocích po 0,5 tak, aby na každé straně bylo alespoň 50 volných pixelů.

```nactiMapu```: ze souboru uroven.txt uloží počet úrovní, výšku a šířku pole a umístění objektů na něm.

```nakresliSe```: vykreslí odpovídající obrazy objektů v požadovaných souřadnicích. Nejprve všechny nepohyblivé prvky a poté všechny pohyblivé prvky nad nimi.

```nakresliObrazek```: má dvě varianty, pro nepohyblivé a pohyblivé objekty. Kreslí jejich obraz se zadaným zvětšením a odsazením.

```pohniVsemiPrvky```: požádá každý pohybující se objekt, aby udělal krok, a na konci zkontroluje, zda byla sesbírána všechna vajíčka. Pokud ano, přejde k dalšímu.

## ```Hra```: 

obsahuje proměnne *„uroven“, „stavHry“, „zbyvaZivotu“* a *„body“*. Take má proměnne maxZivotu a maxUroven, ty slouži pro resetování, jsou načtěné jednou na začatku.

Metody třidy:

```prechodDalNeboVyhra```: Tato metoda vrátí true nebo false, pokud hra ještě neskončila, vrátí true, poté metoda ```prejdiNaNovyUroven``` ve třídě mapa provede logiku pro přechod do další úrovně, jinak false a hra skončí vítězstvím.

```odectiZivotARestartuj```: odečte jeden život a Form1.cs spustí metodu ```timerCekani_Tick```, ktera po pauze 500 milisekund vrátí všechny pohybující se objekty do původní polohy.

```zmenaBodu```: Když farmář do něčeho narazí, ```udelejInterakci``` zavolá tuto metodu a ta již poskytne požadovaný počet bodů v závislosti na tom, do kterého prvku farmář narazil.

```vynulujHru```: vrátí původní nastavení třídy Hra. Protože se data v souboru nemění a není obtížné je uložit, soubor se již nečte.