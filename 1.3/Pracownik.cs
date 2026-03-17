using System;

class Pracownik
{
    // Pola prywatne
    private string imie;
    private string nazwisko;
    private string stanowisko;
    private DateTime dataUrodzenia;
    private string adres;
    private string numerTelefonu;
    private bool czyZatrudniony;
    private double pensja;

    // Konstruktor
    public Pracownik(string imie, string nazwisko, string stanowisko, DateTime dataUrodzenia, string adres, string numerTelefonu, double pensja)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
        this.stanowisko = stanowisko;
        this.dataUrodzenia = dataUrodzenia;
        this.adres = adres;
        this.numerTelefonu = numerTelefonu;
        this.pensja = pensja;
        this.czyZatrudniony = false;
    }

    // Metoda zatrudnienia pracownika
    public void Zatrudnij()
    {
        if (!czyZatrudniony)
        {
            czyZatrudniony = true;
            Console.WriteLine("Pracownik zostal zatrudniony.");
        }
        else
        {
            Console.WriteLine("Pracownik jest juz zatrudniony.");
        }
    }

    // Metoda zwolnienia pracownika
    public void Zwolnij()
    {
        if (czyZatrudniony)
        {
            czyZatrudniony = false;
            Console.WriteLine("Pracownik zostal zwolniony.");
        }
        else
        {
            Console.WriteLine("Pracownik nie jest zatrudniony.");
        }
    }

    // Metoda wyplaty wynagrodzenia
    public void Wyplata()
    {
        if (czyZatrudniony)
        {
            Console.WriteLine("Wyplacono wynagrodzenie: " + pensja + " PLN");
        }
        else
        {
            Console.WriteLine("Nie mozna wyplacic wynagrodzenia - pracownik nie jest zatrudniony.");
        }
    }

    // Metoda awansu
    public void Awansuj(string noweStanowisko, double nowaPensja)
    {
        if (czyZatrudniony)
        {
            stanowisko = noweStanowisko;
            pensja = nowaPensja;
            Console.WriteLine("Pracownik awansowal na stanowisko: " + stanowisko);
        }
        else
        {
            Console.WriteLine("Nie mozna awansowac - pracownik nie jest zatrudniony.");
        }
    }

    // Metoda pomocnicza - wyswietlanie danych
    public void WyswietlInformacje()
    {
        Console.WriteLine("Imie: " + imie);
        Console.WriteLine("Nazwisko: " + nazwisko);
        Console.WriteLine("Stanowisko: " + stanowisko);
        Console.WriteLine("Data urodzenia: " + dataUrodzenia.ToShortDateString());
        Console.WriteLine("Adres: " + adres);
        Console.WriteLine("Telefon: " + numerTelefonu);
        Console.WriteLine("Zatrudniony: " + (czyZatrudniony ? "Tak" : "Nie"));
        Console.WriteLine("Pensja: " + pensja + " PLN");
    }
}