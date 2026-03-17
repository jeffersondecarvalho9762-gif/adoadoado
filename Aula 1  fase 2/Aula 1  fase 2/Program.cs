internal class Program
{
    private static void Main(string[] args)
    {/*
        Console.WriteLine("Hello, World!");
        */
        /*
        Console.WriteLine("Digite um número: ");
        int numero = int.Parse(Console.ReadLine());

        if(numero % 2 == 0)
        {
            Console.WriteLine($"O número {numero} é par");
        }
        else
        {
            Console.WriteLine($"O número {numero} é impar");
        }
        */

        /*
        Console.WriteLine("Escreva dois número inteiros: ");
        int numero = int.Parse(Console.ReadLine());
        int numero1 = int.Parse(Console.ReadLine());

        if(numero > numero1)
        {
            Console.WriteLine($"O maior número é {numero}");
        }
        else if (numero < numero1)
        {
            Console.WriteLine($"O maior número é {numero1}");
        }
        else
        {
            Console.WriteLine("Os números são iguais");
        }
        */
        /*
        int nota = int.Parse(Console.ReadLine());
        int nota1 = int.Parse(Console.ReadLine());
        int nota2 = int.Parse(Console.ReadLine());
        int r; 
        if (nota <= 5)
        {
            Console.WriteLine($"Reprovado, a nota final do aluno é {nota}");
        }
        else
        {
            Console.WriteLine($"Aprovado, a nota final do aluno é {nota}");
        }
        r = (nota + nota1 + nota2 / 3);
        */
        /*
        while (true)
        {
            Console.WriteLine("Digite o primeiro número: ");
            if (!double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.WriteLine("Número inválido, tente novamente.");
                continue;
            }

            Console.WriteLine("Digite a operação (+,-,/,*): ");
            string operacao = Console.ReadLine();

            Console.WriteLine("Digite o segundo número: ");
            if (!double.TryParse(Console.ReadLine(), out double num2))
            {
                Console.WriteLine(":p não vai quebrar meu código, tente novamente)");
                continue;
            }

            double resultado = 0;
            bool valido = true;

            switch (operacao)
            {
                case "+":
                    resultado = num1 + num2;
                    break;
                case "-":
                    resultado = num1 - num2;
                    break;
                case "*":
                    resultado = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                        resultado = (num1 / num2);
                    else
                    {
                        Console.WriteLine("Parabéns, dividiu o número por 0 KKKKKKKKKKK (TENTE NOVAMENTE)");
                        valido = false;
                    }
                    break;
                default:
                    Console.WriteLine("operação iválida ;) tente com +, -, * ou /");
                    valido = false;
                    break;
            }
            if (valido)
            {
                Console.WriteLine($"O resultado é {resultado}");
            }

            Console.WriteLine("Digite 'sair' para parar");
            string continuar = Console.ReadLine().ToLower();
            if (continuar == "sair")
            {
                Console.WriteLine("É nós queiroz, adeus");
                break;
            }
        }
        /*
        Console.WriteLine("Digite a temperatura em Celsius: ");
        double celsius;
        double f;
        celsius = double.Parse(Console.ReadLine());
        Console.WriteLine("A temperatura convertida Fahrenheit");
        f = (celsius * 9 / 5) + 32; 
        Console.WriteLine(f);
        */

        string frase;
        string vogal = "aeiou";

        for(int i = 0; i < 






    }
    }
