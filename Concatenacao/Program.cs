internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Informe seu nome: ");
        string? nome = Console.ReadLine();
        Console.Write("Informe seu sobrenome: ");
        string? sobrenome = Console.ReadLine();
        Console.WriteLine($"Seu nome completo é: {nome} {sobrenome}");
    }
}