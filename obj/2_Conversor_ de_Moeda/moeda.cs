/* Conversor de Moeda Crie um algoritmo que permita fazer três conversões monetárias. O algoritmo deve receber o valor em real (R$) e apresentar os valores conver dos em: 
Dólar (1 dólar = 5,17 reais) 
Euro (1 euro = 6,14 reais) 
 Peso argen no (1 peso argen no = 0,05 reais) */
using System;
class Program
{
    static void Main()
    {
        Console.Write("Digite o valor em reais: ");
        double real = Convert.ToDouble(Console.ReadLine());

        double dolar = real / 5.17;
        double euro = real / 6.14;
        double peso = real / 0.05;

        Console.WriteLine("O valor convertido em Dolar: " + Math.Round(dolar, 2));
                
        Console.WriteLine("O valor convertido em Euro: " +  Math.Round(euro, 2));

        Console.WriteLine("O valor convertido em Peso Argentino: " + Math.Round(peso, 2));

    }


}