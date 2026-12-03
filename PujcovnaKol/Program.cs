namespace PujcovnaKol
{
    class Program
    {
        public static void Main(string[] args)
        {
            JizdniKolo kolo = new JizdniKolo("Kolo");
            ElektroKolo elektrokolo = new ElektroKolo("Elektro kolo", 15);

            Console.WriteLine($"Cena 3h: {kolo.SpocitejCenu(3)} Kč / {elektrokolo.SpocitejCenu(3)} Kč");
            Console.WriteLine($"Vypůjčeno: {kolo.JeVypujceny} / {elektrokolo.JeVypujceny}");

            Console.WriteLine($"Půjčení 15%: {elektrokolo.Vypujcit()} (stav: {elektrokolo.JeVypujceny})");

            Console.WriteLine($"Dobití +5%: {elektrokolo.Dobij(5)}, Půjčení 20%: {elektrokolo.Vypujcit()} (stav: {elektrokolo.JeVypujceny})");

            Console.WriteLine($"Znovu půjčit: {elektrokolo.Vypujcit()}, Dobít: {elektrokolo.Dobij(10)} (baterie: {elektrokolo.NabitiBaterie}%)");

            Console.WriteLine($"Vrátit 1: {elektrokolo.Vratit()}, Vrátit 2: {elektrokolo.Vratit()} (stav: {elektrokolo.JeVypujceny})");

            Console.WriteLine($"Dobít 81: {elektrokolo.Dobij(81)}, Dobít 80: {elektrokolo.Dobij(80)} (baterie: {elektrokolo.NabitiBaterie}%)");
        }
    }
}