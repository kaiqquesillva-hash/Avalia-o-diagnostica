using System;

class Program
{
    static void Main()
    {
        string[] alunos = new string[5];
        double[] notas = new double[5];
        int contador = 0;
        int opcao = 0;

        while (opcao != 4)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Mostrar média das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    if (contador < 5)
                    {
                        Console.Write("Nome do aluno: ");
                        alunos[contador] = Console.ReadLine();

                        Console.Write("Nota do aluno: ");
                        notas[contador] = double.Parse(Console.ReadLine());

                        contador++;
                    }
                    else
                    {
                        Console.WriteLine("Limite de alunos atingido.");
                    }
                    break;

                case 2:
                    Console.WriteLine("=== Lista de Alunos ===");
                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine(alunos[i] + " - Nota: " + notas[i]);
                    }
                    break;

                case 3:
                    double soma = 0;

                    for (int i = 0; i < contador; i++)
                    {
                        soma += notas[i];
                    }

                    if (contador > 0)
                        Console.WriteLine("Média das notas: " + (soma / contador));
                    else
                        Console.WriteLine("Nenhum aluno cadastrado.");
                    break;

                case 4:
                    Console.WriteLine("Programa encerrado.");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            Console.WriteLine();
        }
    }
}
