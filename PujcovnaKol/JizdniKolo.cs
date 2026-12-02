namespace PujcovnaKol
{
    public class JizdniKolo : DopravniProstredek
    {
        public JizdniKolo(string nazev) : base(nazev)
        {
        }

        public override decimal SpocitejCenu(int pocetHodin)
        {
            if (pocetHodin <= 0)
            {
                return 0;
            }

            return pocetHodin * 50;
        }
    }
}