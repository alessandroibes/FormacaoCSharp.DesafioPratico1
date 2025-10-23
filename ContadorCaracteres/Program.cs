internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Digite uma ou mais palavras: ");
        string? texto = Console.ReadLine();
        texto = texto is not null ? texto.Replace(" ", "").Trim() : string.Empty;

        Console.WriteLine($"O texto possui {texto.Length} caracteres");
    }
}