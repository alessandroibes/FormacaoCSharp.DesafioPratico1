internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Insira o primeiro valor: ");
        double valor1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Insira o segundo valor: ");
        double valor2 = Convert.ToDouble(Console.ReadLine());

        double soma = valor1 + valor2;
        double subtracao = valor1 - valor2;
        double multiplicacao = valor1 * valor2;
        double divisao = valor1 / valor2;
        double media = (valor1 + valor2) / 2;

        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine($"Subtração: {subtracao}");
        Console.WriteLine($"Multiplicação: {multiplicacao}");
        Console.WriteLine($"Divisão: {divisao}");
        Console.WriteLine($"Média: {media}");
    }
}