using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        DateTime agora = DateTime.Now;
        CultureInfo cultura = new CultureInfo("pt-BR");

        Console.WriteLine("Escolha o formato de exibição da data:");
        Console.WriteLine("1 - Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos)");
        Console.WriteLine("2 - Apenas a data no formato 01/10/2025");
        Console.WriteLine("3 - Apenas a hora no formato de 24 horas");
        Console.WriteLine("4 - Data com o mês por extenso");
        Console.Write("Iforme sua opção: ");

        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                Console.WriteLine("Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos):");
                Console.WriteLine(agora.ToString("F", cultura));
                break;

            case "2":
                Console.WriteLine("Apenas a data no formato 01/03/2024:");
                Console.WriteLine(agora.ToString("dd/MM/yyyy"));
                break;

            case "3":
                Console.WriteLine("Apenas a hora no formato de 24 horas:");
                Console.WriteLine(agora.ToString("HH:mm:ss"));
                break;

            case "4":
                Console.WriteLine("Data com o mês por extenso:");
                Console.WriteLine(agora.ToString("dd 'de' MMMM 'de' yyyy", cultura));
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
}