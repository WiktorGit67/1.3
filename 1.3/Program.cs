class Program
{
    static void Main()
    {
        Pracownik p1 = new Pracownik(
            "Jan",
            "Kowalski",
            "Programista",
            new DateTime(1990, 5, 12),
            "Gdansk, ul. Przykladowa 1",
            "123456789",
            5000
        );

        p1.Zatrudnij();
        p1.WyswietlInformacje();
        p1.Wyplata();
        p1.Awansuj("Senior Programista", 8000);
        p1.WyswietlInformacje();
        p1.Zwolnij();
    }
}