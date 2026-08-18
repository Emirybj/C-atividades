//O Tabuleiro de Mul plicação (Tabuada Dinâmica) O programa deve solicitar ao usuário um número inteiro. Em seguida, deve exibir a tabuada desse número de 1 a 10. 

using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um número para ver sua tabuada: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            int resultado = numero * i;
            Console.WriteLine($"{numero} x {i} = {resultado}");
        }
    }
}