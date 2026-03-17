internal class Program
{
    private static void Main(string[] args)
    {/*
        Console.WriteLine("Hello, World!");
        */

      
    }
    public double CalcularMedia(double valor1, double valor2, double valor3)
    {
        double soma = valor1 * valor2 + valor3;
        double media = soma / 3;
        return media;
    }
}