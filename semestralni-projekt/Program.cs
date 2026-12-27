string again = "a";

// Řídící cyklus programu
// ToLower() převede vstup na malá písmena, takže program pokračuje při zadání "a" i "A"  
// Jakýkoli jiný vstup program ukončí
while(again.Trim().ToLower() == "a" )
{
    // Vymazání konzole
    Console.Clear();
    
    // Hlavička programu
    Console.WriteLine("********************************************");
    Console.WriteLine("******* Semestrální projekt IS - sk1 *******");
    Console.WriteLine("********************************************");
    Console.WriteLine("************** Záchranná mise **************");
    Console.WriteLine("********************************************");
    Console.WriteLine("************** Ondřej Marušák **************");
    Console.WriteLine("********************************************");
    Console.WriteLine();
    Console.WriteLine();
//Zvolení obížnosti
    Console.WriteLine("=============================");
    Console.WriteLine("     Zvolte obtížnost (1-3)         ");
    Console.WriteLine("=============================");
    Console.WriteLine("[1] Cvičná stěna     (6x8, mírnější počasí)");
    Console.WriteLine("[2] Horská stěna     (10x12, proměnlivé počasí)");
    Console.WriteLine("[3] Extrémní převis  (12x15, extrémní počasí)");
    Console.WriteLine();
    Console.WriteLine();

 int o; 
    while(!int.TryParse(Console.ReadLine(), out o) || o < 1 || o > 3)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste správně obtížnost, zadejte číslo 1-3");
        Console.ResetColor();
        Console.WriteLine();   

    }

    Console.WriteLine();
    Console.WriteLine("=============================");
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Zvolená obtížnost: {o}");
    Console.ResetColor();
    Console.WriteLine("=============================");
    Console.WriteLine();
    Console.WriteLine();



    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}