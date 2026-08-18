/*Segregação de Idade Desenvolver um algoritmo para ler o valor inteiro da idade de uma pessoa e imprimir uma das mensagens: 
se idade <= 13: Criança, se idade > 13 e <= 18: Adolescente, se idade > 18 e <= 60: Adulto e se idade > 60: Idoso. */
using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite sua idade: ");
        int idade = Convert.ToInt32(Console.ReadLine());

        if (idade <= 13)
        {
            Console.WriteLine("você é criança: ");
        }
        else if (idade <= 18)
        {
            Console.WriteLine("Você é adolescente.");
        }
        else if (idade <= 60)
        {
            Console.WriteLine("Você é adulto.");
        }
        else
        {
            Console.WriteLine("Você é idoso.");
        }
    }
}