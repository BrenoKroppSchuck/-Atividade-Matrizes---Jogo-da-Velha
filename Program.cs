#nullable enable
using System;

class JogoDaVelha
{
    static void Main(string[] args)
    {
        string?[,] matriz = new string?[3, 3];

        Console.WriteLine("Preencha a matriz do jogo da velha (use X ou O):");

        // Entrada do usuário
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                string? valor;
                do
                {
                    Console.Write($"Posição [{i},{j}]: ");
                    valor = Console.ReadLine()?.ToUpper();

                } while (valor != "X" && valor != "O");

                matriz[i, j] = valor;
            }
        }

        Console.WriteLine("\nTabuleiro preenchido:");
        ImprimirMatriz(matriz);

        string? vencedor = VerificarVencedor(matriz);

        if (vencedor is not null)
            Console.WriteLine($"\nO vencedor é: {vencedor}");
        else
            Console.WriteLine("\nNão houve vencedor.");
    }

    static void ImprimirMatriz(string?[,] matriz)
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write((matriz[i, j] ?? ".") + " ");
            }
            Console.WriteLine();
        }
    }

    static string? VerificarVencedor(string?[,] m)
    {
        // Linhas
        for (int i = 0; i < 3; i++)
        {
            var a = m[i, 0];
            if (!string.IsNullOrEmpty(a) && a == m[i, 1] && a == m[i, 2])
                return a;
        }

        // Colunas
        for (int j = 0; j < 3; j++)
        {
            var a = m[0, j];
            if (!string.IsNullOrEmpty(a) && a == m[1, j] && a == m[2, j])
                return a;
        }

        // Diagonal principal
        {
            var a = m[0, 0];
            if (!string.IsNullOrEmpty(a) && a == m[1, 1] && a == m[2, 2])
                return a;
        }

        // Diagonal secundária
        {
            var a = m[0, 2];
            if (!string.IsNullOrEmpty(a) && a == m[1, 1] && a == m[2, 0])
                return a;
        }

        return null;
    }
}


// Alunos: Breno Kropp Schuck e Lucas Scortegagna