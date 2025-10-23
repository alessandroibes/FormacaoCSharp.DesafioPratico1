using System.Text.RegularExpressions;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write($"Informe a placa: ");
        string? placa = Console.ReadLine();
        string padraoPlaca = @"^[a-zA-Z]{3}\d{4}$";

        if (Regex.IsMatch(placa ?? "", padraoPlaca))
        {
            Console.WriteLine("Verdadeiro");
        }
        else
        {
            Console.WriteLine("Falso");
        }
    }
}