using Calculator;

internal class Program
{
    static void Main(string[] args)
    {
        double zahl1;
        Console.Write("Bitte geben Sie die erste Zahl ein:");
        while (!double.TryParse(Console.ReadLine(), out zahl1))

        {
            Console.Write("Das ist keine Zahl. Bitte nochmal: ");
        }

        Console.Write("Bitte geben Sie den Operator ein (+  -  * /): ");
        string op = Console.ReadLine();

        while (op != "+" && op != "-" && op != "*" && op != "/")

        {
            Console.Write("Das ist kein gültiger Operator. Bitte +  -  * oder / eingeben: ");
            op = Console.ReadLine();
        }

        double zahl2;
        Console.Write("Bitte geben Sie die zweite Zahl ein:");
        
        while (!double.TryParse(Console.ReadLine(), out zahl2))

        {
            Console.Write("Das ist keine Zahl. Bitte nochmal: ");
        }
       

        double ergebnis = 0;

        switch (op)
        {
            case "+":
                ergebnis = AdditionSubtraction.Add(zahl1, zahl2);
                break;

            case "-":
                ergebnis = AdditionSubtraction.Subtract(zahl1, zahl2);
                break;

            case "*":
                ergebnis = MulDiv.Multiply(zahl1, zahl2);
                break;

            case "/":
                try
                {
                    ergebnis = MulDiv.Divide(zahl1, zahl2);
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Fehler: Division durch Null ist nicht erlaubt.");
                    return;
                }
                break;

            default:
                Console.WriteLine("Ungültiger Operator.");
                return;
        }

        Console.WriteLine("Das Ergebnis ist: " + ergebnis);
    }
}