using System;
using System.Collections.Generic;

public class Program
{
    // Logg for profetier
    private static List<string> logg = new List<string>();

    public static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("---La oss se på fremtiden din--");
            Console.WriteLine("Velg eit alternativ for å gå videre");
            Console.WriteLine("1. Få ein profeti");
            Console.WriteLine("2. See tidligere profetier");
            Console.WriteLine("3. Avslutt");
            
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    StartFortuneTelling();
                    break;
                case "2":
                    ReadLogg();
                    break;
                case "3":
                    Console.WriteLine("Augosjåas ved ein anna annledning.");
                    running = false;
                    break;
                default:
                    VisBakaMelding();
                    break;
            }
        }
    }

    public static void StartFortuneTelling()
    {
        Console.WriteLine("Skriv inn fødselsdatoen din i følgende format DDMMÅÅÅÅ:");
        string inputDate = Console.ReadLine();
                
        if (inputDate.Length == 8 && long.TryParse(inputDate, out _))
        {
            int dag = int.Parse(inputDate.Substring(0, 2));
            int mnd = int.Parse(inputDate.Substring(2, 2));
            int aar = int.Parse(inputDate.Substring(4, 4));

            Console.WriteLine("Bra jobbet, la oss se fremtiden din...");
            Console.WriteLine("Trykk 'F' for å se profetien din.");

            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.F)
            {
                ReadFortune(dag, mnd, aar);
            }
            else
            {
                VisBakaMelding();
            }
        }
        else
        {
            VisBakaMelding();
        }
    }
        
        // Gjorde prosjektet alt for stort for meg å gjøre, meste parten av koden under er fra AI har fikset litt her og der men det er for det meste fra AI.
        
        public static void ReadFortune(int dag, int mnd, int aar)
    {
        // 1. Finn Stjernetegn og Kinesisk info
        string tegn = FinnStjernetegn(dag, mnd);
        var kinesisk = FinnKinesiskInfo(aar);

        // 2. Liste med tilfeldige profetier
        string[] profetier = {
            "En mystisk fremmed vil gi deg et kompliment som involverer osten din.",
            "Stjernene sier du bør unngå gule biler de neste 42 minuttene.",
            "Du vil snart finne noe du mistet i 2019, men du vil angre på at du fant det.",
            "En stor rikdom venter deg, men sannsynligvis bare i form av pantelapper.",
            "Pass deg for duer i dag; de planlegger noe stort.",
            "Din aura er uvanlig lilla i dag, det betyr at du bør spise taco.",
            "Du vil motta en viktig melding fra en baka sandwich i Kansas City."
        };

        // Velg en tilfeldig profeti
        Random rng = new Random();
        string tilfeldigValg = profetier[rng.Next(profetier.Length)];

        // 3. Sjekk tid på døgnet for ekstra effekt
        string tidsMelding = "";
        int time = DateTime.Now.Hour;
        if (time < 10) tidsMelding = "Siden det er så tidlig, er skjebnen din litt tåkete.";
        else if (time > 20) tidsMelding = "Nattens krefter gjør denne profetien ekstra sterk!";
        else tidsMelding = "Midt på dagen er energien din på topp.";

        // 4. Sett sammen hele teksten
        string resultat = $"\n--- DIN SKJEBNE ---\n" +
                          $"Født i {aar}: Element: {kinesisk.AarsElement}  Dyr: {kinesisk.Dyr}.\n" +
                          $"Stjernetegn: {tegn}.\n";

        if (kinesisk.DobbeltElement)
        {
            resultat += "⚠️ DOBBELT ELEMENT OPPDAGET: Dine krefter er ustabile! ⚠️\n";
        }

        resultat += $"\nPROFETI: {tilfeldigValg}\n({tidsMelding})";

        // Skriv ut og lagre i logg
        Console.WriteLine(resultat);
        logg.Add($"[{DateTime.Now:HH:mm}] {tegn}/{kinesisk.Dyr}: {tilfeldigValg}");

        Console.WriteLine("\nTrykk en tast for å fortsette...");
        Console.ReadKey();
    }

    public static void ReadLogg()
    {
        Console.WriteLine("\n--- TIDLIGERE PROFETIER ---");
        if (logg.Count == 0)
        {
            Console.WriteLine("Det er ingen profetier fortalt enda.");
        }
        else
        {
            for (int i = 0; i < logg.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {logg[i]}");
            }
        }
        Console.WriteLine("\nTrykk en tast for å gå tilbake...");
        Console.ReadKey();
    }

    private static string FinnStjernetegn(int dag, int mnd)
    {
        if ((mnd == 3 && dag >= 21) || (mnd == 4 && dag <= 19)) return "Væren";
        if ((mnd == 4 && dag >= 20) || (mnd == 5 && dag <= 20)) return "Tyren";
        if ((mnd == 5 && dag >= 21) || (mnd == 6 && dag <= 21)) return "Tvillingene";
        if ((mnd == 6 && dag >= 22) || (mnd == 7 && dag <= 22)) return "Krepsen";
        if ((mnd == 7 && dag >= 23) || (mnd == 8 && dag <= 22)) return "Løven";
        if ((mnd == 8 && dag >= 23) || (mnd == 9 && dag <= 22)) return "Jomfruen";
        if ((mnd == 9 && dag >= 23) || (mnd == 10 && dag <= 23)) return "Vekten";
        if ((mnd == 10 && dag >= 24) || (mnd == 11 && dag <= 21)) return "Skorpionen";
        if ((mnd == 11 && dag >= 22) || (mnd == 12 && dag <= 21)) return "Skytten";
        if ((mnd == 12 && dag >= 22) || (mnd == 1 && dag <= 19)) return "Steinbukken";
        if ((mnd == 1 && dag >= 20) || (mnd == 2 && dag <= 18)) return "Vannmannen";
        return "Fiskene";
    }

    private static (string Dyr, string AarsElement, bool DobbeltElement) FinnKinesiskInfo(int aar)
    {
        string[] dyr = { "Ape", "Hane", "Hund", "Gris", "Rotte", "Okse", "Tiger", "Kanin", "Drage", "Slange", "Hest", "Geit" };
        string[] elementer = { "Metall", "Metall", "Vann", "Vann", "Tre", "Tre", "Ild", "Ild", "Jord", "Jord" };
        string[] fasteElementer = { "Metall", "Metall", "Jord", "Vann", "Vann", "Jord", "Tre", "Tre", "Jord", "Ild", "Ild", "Jord" };

        int dyrIndex = aar % 12;
        int elementIndex = aar % 10;

        string valgtDyr = dyr[dyrIndex];
        string valgtElement = elementer[elementIndex];
        string fast = fasteElementer[dyrIndex];

        return (valgtDyr, valgtElement, valgtElement == fast);
    }

        
        
        
        public static void VisBakaMelding()
        {
        Console.WriteLine("\nStupid idiote that cant even read, come and 1 v 1 me in kansas city you absolute baka sandwich! >:/");
        Console.WriteLine("Trykk en tast for å gå tilbake...");
        Console.ReadKey();

        }
}