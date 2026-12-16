namespace konsola;

class Program
{
    static void Main(string[] args)
    {  
        try
        {
            Console.Write("Podaj Masę (w gramach): ");
            int masa = int.Parse(Console.ReadLine());
            
            Console.Write("Podaj Wymiar najdłuższego boku (w centymetrach): ");
            int najdluzszy = int.Parse(Console.ReadLine());

            Paczka paczka = new(masa, najdluzszy);

            Console.WriteLine($"Masa: {masa} g");
            Console.WriteLine($"Najdłuższy bok: {najdluzszy} cm");
            Console.WriteLine("-------------------------------------");
            Console.WriteLine($"Gabaryt: {paczka.Gabaryt()}");
            Console.WriteLine($"Wycena: {(float)paczka.Koszt() / 100} zł");
            
        } catch (Exception)
        {
            Console.WriteLine("Niepoprawne wymiary!");
        }     
    }
}
