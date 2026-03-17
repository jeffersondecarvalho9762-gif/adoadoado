using System.Collections.Generic;
internal class Program
{
    private static void Main(string[] args)
    {/*
        Console.WriteLine("Hello, World!");
        */

        /*Array - o array é uma estrutura de tamanho fixo (sempre com o mesmo valor);
        Tamanho definido de dados;
        Não haverá alteração de aumento ou diminuir o tamanho;
        Apenas um tipo de dados.

        List - estruturas
        Pode variar o tamanho durante a execução;
        */
        /*
        string[] diasSemanas = new string[7]
        {
            "Domingo", "Segunda", "Terça", "Quarta","Quinta", "Sexta","Sábado"
        };

        Console.WriteLine(diasSemanas[5]);
        */
        //List

        List<string> alunos = new List<string>();
        alunos.Add("Jefferson");
        alunos.Add("Alex");
        alunos.Add("João");
        alunos.Add("Igor");
        alunos.Sort();

        //Console.WriteLine(alunos[0]);

       /* for (int i = 0; i < alunos.Count; i++)
        {
            Console.WriteLine(alunos[i]);
        }
       */

        foreach(string aluno in alunos)
        {
            Console.WriteLine(aluno);
        }

        /*
         Ordenarção

        alunos.Sort();
        alunos.Reverse();
        v
        */


    }
}