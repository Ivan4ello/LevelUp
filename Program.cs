using System.Text.Json;
// Globale Variablen und Listen
string datei = "level.json";
int gesamt_xp = 0;
bool laeuft = true;

// Statt zwei Listen (hobbys & minutenliste) gibt es jetzt eine Liste mit Objekten:
List<Aktivitaet> aktivitaeten = new List<Aktivitaet>();

//Liste mit mindestens 8 Challenges
List<Challenge> challenges = new List<Challenge>
{
    new Challenge { Text = "30 Minuten ohne Handy draußen verbringen", BonusXp = 150},
    new Challenge { Text = "Bring jemandem einen Trick bei", BonusXp = 200},
    new Challenge { Text = "Probiere ein Hobby, das du noch nie gemacht hast", BonusXp = 250},
    new Challenge { Text = "Trainiere 45 Minuten am Stück", BonusXp = 180},
    new Challenge { Text = "Lies 20 Seiten in einem Buch", BonusXp = 120},
    new Challenge { Text = "Mach eine kurze Pause und trink ein Glass Wasser", BonusXp = 50},
    new Challenge { Text = "Übe eine schwierige Stelle 15 Minuten lang", BonusXp = 140},
    new Challenge { Text = "Teile deinen Fortschritt mit einem Freund", BonusXp = 100},
    new Challenge { Text = "Mache einen 20-minütigen Spaziergang", BonusXp = 120},
    new Challenge { Text = "Schreibe 30 Minuten lang neuen Code ohne Pause", BonusXp = 180}
};
// Beim Start laden und XP Berechnen
Laden();
BerechneGesamtXp();
//# Begrüssung
Console.WriteLine("=== LevelUp ===");
Console.Write("Wie Heißt du?");
string name = Console.ReadLine() ?? "Spieler";

Console.Write("Was ist dein Lieblingshobby? ");
string lieblingshobby  = Console.ReadLine() ?? "Hobby";

Console.WriteLine($" Hi {name}! Lass uns dein {lieblingshobby}-Level steigern. ");


// Hauptschleife für das Menü
while (laeuft)
{
    Console.WriteLine();
    Console.WriteLine("1 = Aktivatät eintragen | 2 = Forschritt | 3 = Logbuch | 4 = Löschen | 5 = Challenge des Tages | 6 = Meistgespieltes Hobby (7 Tage) | 7 = Meine Abzeichen | 0 = Beenden ");
    Console.Write("Deine Wahl: ");
    string wahl = Console.ReadLine() ?? "";

    switch (wahl)
    {
        case "1":
            AktivitaetEintragen();     
            break;  
        case "2":
            FortschrittZeigen();
            break;
        case "3": 
            LogbuchZeigen();
            break;
        case "4":
            EintragLoeschen();
            break;
        case "5":
            ChallengeDesTages();
            break;
        case "6":
            MeistgespieltesHobbyZeigen();
            break;
        case "7":
            MeineAbzeichenZeigen();
            break;
        case "0":
            laeuft = false;
            break;
        default: 
            Console.WriteLine("Diese Auswahl gibt es nicht!");
            break;
    }
}
Console.WriteLine("Bis zum nächsten Level-Up!");


//==== 4. Methoden
// Daten als JSON speichern
void Speichern()
{
    JsonSerializerOptions optionen = new JsonSerializerOptions {WriteIndented = true};
    string json = JsonSerializer.Serialize(aktivitaeten, optionen);
    File.WriteAllText( datei, json );
}
//Daten aus JSON laden mit Fehlerbehandlung
void Laden()
{
    if (File.Exists(datei))
    {
        try
        {
            string json = File.ReadAllText(datei);
            aktivitaeten = JsonSerializer.Deserialize<List<Aktivitaet>>(json) ?? new List<Aktivitaet>();
        }
        catch
        {
            Console.WriteLine("Fehler beim Laden der Datei levelup.json! Die Datei scheint beschädigt zu sein.");
            aktivitaeten = new List<Aktivitaet>();
        }
    }
}
//BONUS: Gesamt-XP aus allen geladenen Aktivitäten neu berechnen
void BerechneGesamtXp()
{
    gesamt_xp = 0;
    foreach (Aktivitaet eintrag in aktivitaeten)
    {
        gesamt_xp += eintrag.Minuten * 10;
    }
}
 // Menüpunkt 1: Neue Aktivatät eintragen
void AktivitaetEintragen()
{
    Console.WriteLine("---Aktivität eintragen---");
    Console.Write("Welches Hobby hast du gemacht? ");
    string hobby = Console.ReadLine() ?? "Unbekannt";

    int minuten = FrageZahl("Dauer in Minuten (1 bis 600):", 1, 600);

//Neues Objekt erstellen und zur Liste hinzufügen
    Aktivitaet neu = new Aktivitaet();
    neu.Hobby = hobby;
    neu.Minuten = minuten;
    neu.Datum = DateTime.Now;
    aktivitaeten.Add(neu);

// XP-Berechnung mit Boni
    Speichern();
    int xp = minuten * 10;

    DayOfWeek heute = DateTime.Now.DayOfWeek;
    if (heute == DayOfWeek.Saturday || heute == DayOfWeek.Sunday)
    {
        xp *= 2;
        Console.WriteLine("Wochenend-Bonus: Doppelte XP!");
    }
    Console.Write("Warst du draußen? (j/n)");
    bool draussen = Console.ReadLine() == "j";
    if (draussen && minuten >= 30)
    {
        xp += 100;
        Console.WriteLine("Frischluft-Bonus: +100 XP!");
    }
        string text = minuten >= 60 ? "Stärke Session!" : "Guter Anfang!";
        Console.WriteLine(text);

    
       gesamt_xp += xp;
        Console.WriteLine($"Du hast {xp} XP erhalten!");
}
// Menüpunkt 2: Fortscritt, Rang und XP-Balken anzeigen
void FortschrittZeigen()
{
    Console.WriteLine("---Dein Fortschritt---");
    int level = XpRechner.BerechneLevel(gesamt_xp);
    string rang = BestimmeRang(level);
    int bisZumNaechsten = 500 - (gesamt_xp % 500);

    Console.WriteLine($"Level:{level} | Rang:{rang} | XP: {gesamt_xp}.");
    Console.WriteLine($"Noch {bisZumNaechsten} XP bis zum nächsten Level.");

    Console.Write("XP-Balken: ");
    int felder = gesamt_xp % 500 / 50;     // 0 bis 9 Felder 
    for (int i = 0; i < 10; i++)
    {
        Console.Write(i < felder ? "#" : "-");
                
    }         
    Console.WriteLine();
}
// Menüpunkt 3: Logbuch und Statistike
void LogbuchZeigen()
{
    Console.WriteLine("---Logbuch---");
    if (aktivitaeten.Count == 0)
    {
        Console.WriteLine("Noch keine Eingeträge - Zeit für dein Hobby!");
        return;
    }
    Console.WriteLine($"Du hast {aktivitaeten.Count} Eingeträge:");
    for (int i = 0; i < aktivitaeten.Count; i++)
    {
        Aktivitaet eintrag = aktivitaeten[i];
        Console.WriteLine($"{i+1}. {eintrag.Datum:dd.MM} {eintrag.Hobby} - {eintrag.Minuten} min");
    }       
     //Gesamte Dauer berechnen          
    int summe = 0;
    foreach (Aktivitaet eintrag in aktivitaeten)
    {
        summe += eintrag.Minuten;
    }
    Console.WriteLine($"Gesamte Dauer: {summe} Minuten");

    //Längste Session finden
    int maxMinuten = 0;
    string bestesHobby = "";
    foreach (Aktivitaet eintrag in aktivitaeten)
    {
        if (eintrag.Minuten > maxMinuten)
        {
            maxMinuten = eintrag.Minuten;
            bestesHobby = eintrag.Hobby;
        }
    }
    Console.WriteLine($"Längste Session: {bestesHobby} mit {maxMinuten} Minuten");        
    //Gesamtminuten pro Hobby berechnen
    List<string> bereitsGezahlt = new List<string>();
    Console.WriteLine("Gesamtminuten pro Hobby:");

    foreach(Aktivitaet eintrag in aktivitaeten)
    {
        string aktuellesHobby = eintrag.Hobby;
        if (!bereitsGezahlt.Contains(aktuellesHobby))
        {
            bereitsGezahlt.Add(aktuellesHobby);
            int hobbySumme = 0;
            foreach (Aktivitaet a in aktivitaeten)
            {
                if (a.Hobby == aktuellesHobby)
                {
                    hobbySumme += a.Minuten;
                }
            }
            Console.WriteLine($"{aktuellesHobby}:{hobbySumme} Minuten");
        }
    }
}
// Menüpunkt 4:Eintrag nach Nunner Löschen
void EintragLoeschen()
{
    if (aktivitaeten.Count == 0)
    {
        Console.WriteLine("Es gibt kein Einträge zum Löschen.");
        return;
    }

    LogbuchZeigen();
    int nummer = FrageZahl($"Welchen Eintrag möchtest du Löschen (1 bis {aktivitaeten.Count})?", 1, aktivitaeten.Count);
    int index = nummer - 1;

    aktivitaeten.RemoveAt(index);
    Speichern();
    Console.WriteLine($"Eintrag gelöscht.");
}
// Menüpunkt 5: Challenge des Tages
void ChallengeDesTages()
{
    Console.WriteLine("---Challenge des Tages---");

    // Bonus: mit DateTime.Today.DayOfYear bleibt die Challenge den ganzen Tag gleich.
    //Für Aufgabe 4
    Random tagesZufall = new Random(DateTime.Today.DayOfYear);
    int zufall = tagesZufall.Next(challenges.Count);

    Challenge heute = challenges[zufall];
    Console.WriteLine($"Challenge: {heute.Text} (+{heute.BonusXp})");

    Console.Write("Geschafft? (j/n): ");
    string antwort = (Console.ReadLine() ?? "").ToLower();

    if (antwort == "j")
    {
        gesamt_xp += heute.BonusXp;
        Console.WriteLine($"Super! Du hast +{heute.BonusXp} Bonus-XP erhalten!");
    }
    else
    {
        Console.WriteLine("Kein Problem, versuch es später noch einmal!");
    }
}
// Menüpunkt 6: Meistgespieltes Hobby der letzten 7 Tage
void MeistgespieltesHobbyZeigen()
{
    Console.WriteLine("---Meistgespieltes Hobby der letzten 7 Tage---");

    DateTime heute = DateTime.Today;
    DateTime vor7Tagen = heute.AddDays(-6);
    List<string> bereitsGezahlt = new List<string>();
    string meistgespieltesHobby = "";
    int meistgespielteMinuten = 0;

    foreach (Aktivitaet eintrag in aktivitaeten)
    {
        if (eintrag.Datum.Date >= vor7Tagen && eintrag.Datum.Date <= heute)
        {
            string aktuellesHobby = eintrag.Hobby;
            if (!bereitsGezahlt.Contains(aktuellesHobby))
            {
                bereitsGezahlt.Add(aktuellesHobby);
                int hobbySumme = 0;

                foreach (Aktivitaet andererEintrag in aktivitaeten)
                {
                    if (andererEintrag.Datum.Date >= vor7Tagen &&
                        andererEintrag.Datum.Date <= heute &&
                        andererEintrag.Hobby == aktuellesHobby)
                    {
                        hobbySumme += andererEintrag.Minuten;
                    }
                }

                if (hobbySumme > meistgespielteMinuten)
                {
                    meistgespielteMinuten = hobbySumme;
                    meistgespieltesHobby = aktuellesHobby;
                }
            }
        }
    }

    if (meistgespieltesHobby == "")
    {
        Console.WriteLine("In den letzten 7 Tagen gibt es noch keine Aktivitäten.");
    }
    else
    {
        Console.WriteLine($"Meistgespieltes Hobby: {meistgespieltesHobby}");
        Console.WriteLine($"Gesamte Spielzeit: {meistgespielteMinuten} Minuten");
    }
}
// Menüpunkt 7: Eigene Abzeichen anzeigen
void MeineAbzeichenZeigen()
{
    Console.WriteLine("---Meine Abzeichen---");
    List<string> abzeichen = AbzeichenPruefer.PruefeAbzeichen(aktivitaeten, gesamt_xp);

    if (abzeichen.Count == 0)
    {
        Console.WriteLine("Du hast noch keine Abzeichen. Weiter so!");
        return;
    }

    foreach (string einzelnesAbzeichen in abzeichen)
    {
        Console.WriteLine($"- {einzelnesAbzeichen}");
    }
}
// Hilfmethoden
string BestimmeRang(int level)
{
    if (level >= 10) return "Legende";
    if (level >=5) return "Profi";
    if (level >=2) return "Fortgeschritten";
    return "Neuling";
}
int FrageZahl (string frage, int min, int max)
{
    int zahl;
    bool gueltig = false;

    do
    {
        Console.Write(frage);
        string eingabe = Console.ReadLine() ?? "";

        if (int.TryParse(eingabe, out zahl) && zahl >= min && zahl <= max)
        {
            gueltig = true;
        }
        else
        {
            Console.WriteLine($"Bitte eine gültige Zahl zwischen {min} und {max} eingeben!");
        }
    }while (!gueltig);

    return zahl;
}