//Área de um Retângulo: Escrever um algoritmo que receba a altura e a largura de um retângulo e calcule a sua área. 
using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a base do retangulo: ");
        double largura = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a altura do retangulo: ");
        double altura = Convert.ToDouble(Console.ReadLine());

        double area = largura * altura; 

        Console.WriteLine("A area do retangulo e: " + area);
    }
}