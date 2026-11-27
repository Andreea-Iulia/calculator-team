internal class Program
{
    static void Main(string[] args)
    {
        Console.Write("Bitte geben Sie die erste Zahl ein:");
        double zahl1 = double.Parse(Console.ReadLine());

        Console.Write("Bitte geben Sie den Operator ein: + / - oder * / :");
        string op = Console.ReadLine();

        Console.Write("Bitte geben Sie die zweite Zahl ein:");
        double zahl2 = double.Parse(Console.ReadLine());

        double ergebnis = 0;

        switch (op)
        {
            case "+":
                ergebnis = 0;
                break;

            case "-":
                ergebnis = 0;
                break;

            case "*":
                ergebnis = 0;
                break;

            case "/":
                ergebnis = 0;
                break;
        }

        Console.WriteLine("Das Ergebnis ist: " + ergebnis);
    }
}