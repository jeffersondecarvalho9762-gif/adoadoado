internal class Program
{
    private static void Main(string[] args)
    {/*
        Console.WriteLine("Hello, World!");
        */


        /*
        string palavra = "teste";
        int tamanho = palavra.Length;

        Console.WriteLine(tamanho);

        for (int a = 0; a < 10; a++)
        {
            Console.WriteLine(a);
        }
        */
        /*
        static int Subtrair(int a, int b)
        {
            return a - b;
        }

        int subtracao = Subtrair(1, 2);
        Console.WriteLine(subtracao);
        */
        /*
        static void Mensagem()
        {
            if ()
            Console.WriteLine("Oiiiiiiiiiiiiiiiii");
        }

        Mensagem();
        */

        static void Horario (int hora)
        {
            if (hora >= 12 && hora <= 23)
            {
                Console.WriteLine("Acenda a luz");
            }
            else if (hora < 12)
            {
                Console.WriteLine("Apaga a luz");
            }

            Console.WriteLine("Digite o Horário: ");
            int h = int.Parse(Console.ReadLine());
            Horario(h);

        }
    }

}