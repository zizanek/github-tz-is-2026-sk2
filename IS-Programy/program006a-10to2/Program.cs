using System.Data.Common;

Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - max a min + obrazec *****");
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


    // Jádro konkrétního algortimu 

    // Hledání maxima, minima a jejich umístění
    int max = myRandNumbs[0]; // Předpokládáme, že nultý prvek v poli je maximem
    int min = myRandNumbs[0]; // Předpokládáme, že nultý prvek v poli je minimem
    int posMax = 0;
    int posMin = 0;

    for(int i = 1; i < n; i++)
    {
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;     
        }

        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("==============================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("==============================================");
    Console.WriteLine();

    // Nová část - převod maxima do binární (dvojkové) soustavy

    // Ošetření speciálních případů (nula a záporná čísla)
    if(max == 0)
    {
        Console.Write($"Binární zápis maxima ({max}): 0");
    }
    else if(max < 0)
    {
        Console.Write("Maximum je záporné číslo - nebudeme převádět.");   
    }
    else 
    {
        // Pracovní proměnná, abychom si hodnotu původního maxima nepřepsali
        int tempMax = max;

        // Pole pro uložení zbytků po celočíselném dělení (datový typ int má max 32 bitů, velikost 32 tedy vždy stačí)
        int[] remainders = new int[32];
        int count = 0; // Počítadlo, kolik bitů (zbytků) jsme získali

        // Hlavní cyklus pro převod do binární soustavy
        while(tempMax > 0)
        {
            // Zbytek po dělení základem soustavy (v případě binární soustavy je to 2)
            remainders[count] = tempMax % 2;

            // Celočíselné dělení 2 (proto, abychom se posunuli na další řád)
            tempMax = tempMax / 2;

            // Zvyšení počtu nalezených zbytků
            count++; 
        }

        // Výpis zbytků, ale v opačném pořadí (od posledního k prvnímu)
        Console.Write($"Binární zápis maxima ({max}): ");
        for(int i = count-1; i >= 0; i--)
        {
            Console.Write(remainders[i]);
        }
        Console.WriteLine();
    }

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



