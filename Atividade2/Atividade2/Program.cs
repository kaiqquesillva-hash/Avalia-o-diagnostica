using System;

class Program
{
    static void Main()
    {
        int primeiroNumero, segundoNumero;

        Console.Write("Digite o primeiro número: ");
        primeiroNumero = int.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        segundoNumero = int.Parse(Console.ReadLine());

        if (primeiroNumero < segundoNumero)
        {
            for (int i = primeiroNumero; i <= segundoNumero; i++)
            {
                Console.WriteLine(i);
            }
        }
        else
        {
            Console.WriteLine("O primeiro número deve ser menor que o segundo número.");
        }
    }
}