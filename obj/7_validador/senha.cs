/*Validador de Senha (Tenta vas Limitadas): Crie um programa que defina uma senha "mestra" (ex: "Csharp123"). O usuário  deve tentar acertar a senha. 
Enquanto ele errar, o programa diz "Senha Incorreta" e pede novamente. */
using System;

class Program
{
    static void Main()
    {
        string senha = "Csharp123";
        string tentativa = "";

        while (tentativa != senha)
        {
            Console.Write("Digite a senha: ");
            tentativa = Console.ReadLine();

            if (tentativa != senha)
            {
                Console.WriteLine("Senha Incorreta\n");
            }
        }

        Console.WriteLine("Senha Correta! Bem-vindo.");
    }
}