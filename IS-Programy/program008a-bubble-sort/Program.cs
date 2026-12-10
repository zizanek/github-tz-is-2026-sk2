using System.Diagnostics;


Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - řazení pomocí Bubble sortu *****");
    Console.WriteLine("******************************************");
    Console.WriteLine("************** Tomáš Žižka ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0 )
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }

  
    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    // Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();

    // Jádro konkrétního algortimu 
    
    // Deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); // Pevný seed pro testovací účely (vždy stejná čísla)

    Console.WriteLine("Generovaná čísla: ");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Řazení pole pomocí bubble sortu

    // Proměnné pro analýzu
    long numberCompare = 0; // Počet porovnání dvou prvků
    long numberChange = 0;  // Počet provedených výměn

    
    

    // Stopky
    Stopwatch myStopwatch = new Stopwatch(); 
    myStopwatch.Start();

    Console.WriteLine();
    Console.WriteLine("=========================================================");
    Console.WriteLine("Začátek řazení");
    Console.WriteLine("=========================================================");
    Console.WriteLine();
    // Vnější cyklus, který určuje počet průchodů polem (pro n prvků stačí n-1 průchodů)
    for(int i = 0; i < n - 1 ; i++)
    {
        // Vnitřní cyklus: porovnává sousední prvky a největší/nejmenší prvek probublal nakonec
        // Neporovnáváme již seřazené prvky (" - i")
        for(int j = 0; j < n - 1 - i; j++)
        {   
            numberCompare++; // Započítáme každé porovnání dvou prvků
            // Porovnání aktuálního prvku s prvkem následujícím
            if(myRandNumbs[j] < myRandNumbs[j+1])
            {
                // Prohození hodnot pomocí pomocné proměnné (tzv. trojúhelníková výměna)
                int tmp = myRandNumbs[j+1];
                myRandNumbs[j+1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;

                numberChange++; // Započítáme provedenou výměnu
                
            }
        } 
    }

    myStopwatch.Stop();
    Console.WriteLine();
    Console.WriteLine("=========================================================");
    Console.WriteLine("Konec řazení");
    Console.WriteLine("=========================================================");
    Console.WriteLine();


    // Výpis seřazeného pole
    Console.WriteLine();
    Console.WriteLine("=========================================================");
    Console.WriteLine("Výpis seřazeného pole pomocí algoritmu Bubble sort:");
    for(int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine("=========================================================");
    Console.WriteLine();


    // Výpis výsledků analýzy algoritmu
    Console.WriteLine();
    Console.WriteLine("=========================================================");
    Console.WriteLine("Analýza algoritmu Bubble sort: ");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine($"Čas potřebný na seřazení pomocí Bubble sortu: {myStopwatch.Elapsed}");
    Console.WriteLine("=========================================================");
    Console.WriteLine();

    // Konec jádra konkrétního algoritmu


    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}   



