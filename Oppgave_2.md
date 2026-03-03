Oppgave lag ein kode som er dynamisk og responderer på forskjellige innput som tid og alder/eller annet.

Program som returnerer daglige profetier basert på stjernetegn og kinesisk år.

Trenger 
liste for stjernetegn (json)
liste for kinesisk år  (Json)
liste for kinesisk år element (json)
liste for tid
liste for input
liste for fiksbare tilbakemeldinger

input for fødselsdato

lagring av gamle profetier/profilering

avslutting av programm

metode for å lese input

metode for å komme med profilering

metode for fiksbare tilbakemeldinger

private List<string> logg = new List<string>();

Public static Main

bool running = true;

while (running):

Console.WriteLine("Hei")
Console.WriteLine("Press ein av valgene for å gå videre i programmet")
Console.WriteLine("1. Få daglig avlesning")
Console.WriteLine("2. Se tidligere avlesninger")
Console.WriteLine("3. Avslutt")



switch
{

case 1:

Console.WriteLine("Skriv inn fødselsdatoen din her");
Console.WriteLine("Format: ddmmåååå");
Console.WriteLine("Alle feltene må fylles ut");
Console.WriteLine("Bare tall er lov");

string? input = new ReadLine("");
    if (int.tryParse(input, out int result)) {
        console.WriteLine("Bra jobbet det er håp for deg fremdeles, la oss se fremtiden din");
        console.WriteLine("Trykk F knappen for å gå videre")
        string? y = Console.ReadKey("");
        if (y = f)
            readFortune();

            break;
        else
            Console.WriteLine("Stupid idiote that cant evene read, come and 1 v 1 me in kansas city you absolute baka sandwitch!  >:/$(\");
            Console.WriteLine("\nTrykk ein tast for å gå tilbake til menyen");
            Console.ReadKey();
            break;
    else
        Console.WriteLine("Stupid idiote that cant evene read, come and 1 v 1 me in kansas city you absolute baka sandwitch!  >:/$(\");
        Console.WriteLine("\nTrykk ein tast for å gå tilbake til menyen");
        Console.ReadKey();
        break;

    }

    case 2:
        if (logg.count == 0) 
        {
            Console.WriteLine("Det er ingen profetier fortalt ennda");
        }
         
         else
         {   
            readlogg()
        }

        console.WriteLine("Press ein knapp for å gå tilbake");
        console.ReadKey();
        break;

    case 3:
        Console.WriteLine("Augosjåas med ein anna annledning.")
        bool running = false
        break;

default:
    Console.WriteLine("Stupid idiote that cant evene read, come and 1 v 1 me in kansas city you absolute baka sandwitch!  >:/$(\");
    Console.WriteLine("\nTrykk ein tast for å gå tilbake til menyen");
    Console.ReadKey();
    break;
}

public void readLogg {
   for (logg.count; i++)
            Console.WriteLine("${i}"); 
}


Trenger 2 metoder
ein for å finne stjerne tegn og kinesisk år og element og å sjekke for om det er dobbelt 
ein for å finne sjekke den nå værende tiden for å finne ut og lage profeti.

public void readFortune {

}

