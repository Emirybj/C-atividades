//Qual é o Maior e o Menor? Receber dois números inteiros e informar qual valor lido é o menor e qual é o maior. 
using System;
class Program
{
    static void Main()
    {
        Console.Write("Digite o primeiro número inteiro: ");
        int numero1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o segundo número inteiro: ");
        int numero2 = Convert.ToInt32(Console.ReadLine());

        if (numero1 > numero2)
        {
            Console.WriteLine("O maior número é: {numero1}");
            Console.WriteLine("O menor número é: {numero2}");
        }
        else if (numero2 > numero1)
        {
            Console.WriteLine($"O maior número é: {numero2}");
            Console.WriteLine($"O menor número é: {numero1}");
        }
        else
        {
            Console.WriteLine("Os dois números digitados são iguais.");
        }
    }
}