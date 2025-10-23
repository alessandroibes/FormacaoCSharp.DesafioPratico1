internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Informe seu nome: ");
        string? nome = Console.ReadLine();
        Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!");
    }
}