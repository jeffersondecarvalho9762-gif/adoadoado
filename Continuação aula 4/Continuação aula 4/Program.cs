using Microsoft.VisualBasic;
using System.Security.Cryptography.X509Certificates;

internal class Program
{
    
    private static void Main(string[] args)
    {



        /*
        static double CalcularMedia(double valor1, double valor2, double valor3)
    {
        double soma = valor1 + valor2 + valor3;
        double media = soma / 3;
        return media;
    }
        Console.WriteLine("Escreva as notas: ");
        double valor1 = double.Parse(Console.ReadLine());
        double valor2 = double.Parse(Console.ReadLine());
        double valor3 = double.Parse(Console.ReadLine());
        Console.WriteLine($"A méida é {CalcularMedia(valor1, valor2, valor3)}");
        */

        /*
        static int MaiorValor(int v1, int v2)
        {
            if (v1 > v2)
            {
                return v1;
            }
            else
            {
                return v2;
            }
        }

        Console.WriteLine("Digite dois valores inteiros: ");
        int v1 = int.Parse(Console.ReadLine());
        int v2 = int.Parse(Console.ReadLine());
        Console.WriteLine($"O maior valor é {MaiorValor(v1, v2)} ");
        */

        /*
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int maior = Math.Max(a, b);
        Console.WriteLine($"O maior número é: {maior}");
        */

        /*
        static double RetanguloArea(double x, double y)
        {
            return (x * y);
        }

        Console.WriteLine("Digite a base do retângulo: ");
        double c = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a altura do rentângulo: ");
        double v = double.Parse(Console.ReadLine());
        Console.WriteLine($"O resultado é {RetanguloArea(c, v)}");
        */
        /*
        DateTime now = DateTime.Now;
        string data = now.ToString("yyyy/MM/dd");
        Console.WriteLine(data);
        */


        /*
        static bool NumeroPrimo (int valor)
        {
            if (valor <= 1)
            {
                return false;
            }
            if (valor == 2)
            {
                return true;
            }
            if (valor %  2 == 0)
            {
                return false;
            }

            int fim = (int)Math.Sqrt(valor);

            for (int i = 3; i <= fim; i += 2)
            {
                if (valor % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        Console.WriteLine("Digite um número: ");
        int a = int .Parse(Console.ReadLine());
        bool resultado = NumeroPrimo(a);

        if (resultado)
        {
            Console.WriteLine($"O número {a} é um número primo");
        }
        else
        {
            Console.WriteLine($"O número {a} não é primo");
        }
        */

        /*
        string palavra = Console.ReadLine();
        string palavra2 = palavra.Replace(" ", "-");
        Console.WriteLine(palavra2);
        */
        /*
      static bool PalidromoCheck(string palavra)
        {
            string palavraMiuscula = palavra.ToLower();

            int esquerda = 0;
            int direita = palavraMiuscula.Length - 1;

            while (esquerda < direita)
            {
                if (palavraMiuscula[esquerda] != palavraMiuscula[direita])
                    return false;
                esquerda++;
                direita--;
            }

            return true;
        }

        {
            string a = Console.ReadLine();
            Console.WriteLine(PalidromoCheck(a));
        }
        */

        static int ContaPalavra(string a)
        {
            if (string.IsNullOrWhiteSpace(a))
                return 0;

            string[] palavras = a.Split(new char[] { ' ', '\t', '\n', '\r'}, StringSplitOptions.RemoveEmptyEntries);

            return palavras.Length;
        }

        Console.WriteLine("Escreva uma frase para ser contada");
        string abroba = Console.ReadLine();
        int quantidade = ContaPalavra(abroba);
        Console.WriteLine($"A frase tem {quantidade} palavras");
        























    }
}