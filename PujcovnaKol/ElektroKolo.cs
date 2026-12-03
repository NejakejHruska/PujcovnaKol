namespace PujcovnaKol
{
    public class ElektroKolo : DopravniProstredek
    {
        public int NabitiBaterie { get; private set; }

        public ElektroKolo(string nazev, int nabitiBaterie) : base(nazev)
        {
            if (nabitiBaterie < 0 || nabitiBaterie > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(nabitiBaterie), "Počáteční nabití musí být celé číslo od 0 do 100 včetně");
            }
            
            NabitiBaterie = nabitiBaterie;
        }

        public override bool Vypujcit()
        {
            if (NabitiBaterie < 20)
            {
                return false;
            }

            return base.Vypujcit();
        }

        public override decimal SpocitejCenu(int pocetHodin)
        {
            decimal zakladniCena = base.SpocitejCenu(pocetHodin);
            if (zakladniCena == 0)
            {
                return 0;
            }

            return zakladniCena + 80;
        }

        public bool Dobij(int procentniBody)
        {
            if (JeVypujceny || procentniBody <= 0 || NabitiBaterie + procentniBody > 100)
            {
                return false;
            }

            NabitiBaterie += procentniBody;
            return true;
        }
    }
}