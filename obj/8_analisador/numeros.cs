/*Analisador de Números (O "Sen nela"): O programa deve pedir para o usuário digitar vários números, um após o outro. Quando o usuário digitar 0, o programa para de pedir números e exibe: 
A soma total dos números digitados. 
A média aritmé ca dos números. 
Qual foi o maior número digitado. */

using System;

class Program
{
    static void Main()
    {
        int numero;
        int soma = 0;
        int quantidade = 0;

        int maior = int.MinValue;

        while (true)
        {
            Console.Write("Digite um número (0 para parar): ");
            numero = Convert.ToInt32(Console.ReadLine());

            if (numero == 0)
            {
                break;
            }

            soma += numero;
            quantidade++;

            if (numero > maior)
            {
                maior = numero;
            }
        }

        if (quantidade > 0)
        {
            double media = (double)soma / quantidade;

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Soma total: {soma}");
            Console.WriteLine($"Média aritmética: {media:F2}");
            Console.WriteLine($"Maior número digitado: {maior}");
        }
        else
        {
            Console.WriteLine("\nNenhum número válido foi digitado.");
        }
    }
}