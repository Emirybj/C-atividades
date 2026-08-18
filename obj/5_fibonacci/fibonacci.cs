/* Fibonacci Criar um algoritmo que receba um valor posi vo inteiro e imprima a sequência Fibonacci até o valor lido. Por exemplo: 
caso o usuário insira o número 15, o programa deve imprimir na tela os números 0, 1, 1, 2, 3, 5, 8, 13. */ 
using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o valor limite para a sequência: ");
        int limite = Convert.ToInt32(Console.ReadLine());

        
        int num1 = 0;
        int num2 = 0;
        int num3 = 1;

        
        if (limite >= 0) Console.Write($"{num1}, {num2}");
        if (limite >= 1) Console.Write($", {num3}");


        int proximo = num1 + num2 + num3;

        
        while (proximo <= limite)
        {
            Console.Write($", {proximo}");

            num1 = num2;
            num2 = num3;
            num3 = proximo;

            
            proximo = num1 + num2 + num3;
        }

        Console.WriteLine(); 
    }
}