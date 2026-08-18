//O Desenhador de Pirâmides (Loops Aninhados): Peça ao usuário a altura de uma pirâmide (ex: 5). O programa deve desenhar uma escada/pirâmide usando o caractere asterisco (*).
using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a altura da pirâmide: ");
        int altura = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= altura; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
    }
}