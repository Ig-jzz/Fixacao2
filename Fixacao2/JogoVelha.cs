using System;

class JogoVelha
{
    static char[,] tabuleiro = new char[3, 3];

    static void InicializarTabuleiro()
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                tabuleiro[i, j] = ' ';
    }

    static void MostrarTabuleiro()
    {
        Console.WriteLine("\n  0   1   2");
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"{i} ");
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"{tabuleiro[i, j]}");
                if (j < 2) Console.Write(" | ");
            }
            Console.WriteLine();
            if (i < 2) Console.WriteLine("  ---------");
        }
    }

    static bool VerificarVitoria(char jogador)
    {
        for (int i = 0; i < 3; i++)
        {
            if (tabuleiro[i, 0] == jogador && tabuleiro[i, 1] == jogador && tabuleiro[i, 2] == jogador)
                return true;
            if (tabuleiro[0, i] == jogador && tabuleiro[1, i] == jogador && tabuleiro[2, i] == jogador)
                return true;
        }

        if (tabuleiro[0, 0] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 2] == jogador)
            return true;
        if (tabuleiro[0, 2] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 0] == jogador)
            return true;

        return false;
    }

    static bool TabuleiroCompleto()
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (tabuleiro[i, j] == ' ')
                    return false;
        return true;
    }

    // 👇 ÚNICA MUDANÇA REAL
    public void Jogar()
    {
        InicializarTabuleiro();
        char jogadorAtual = 'X';

        while (true)
        {
            MostrarTabuleiro();
            Console.WriteLine($"\nJogador {jogadorAtual}:");

            try
            {
                Console.Write("Linha (0-2): ");
                int linha = Convert.ToInt32(Console.ReadLine());

                Console.Write("Coluna (0-2): ");
                int coluna = Convert.ToInt32(Console.ReadLine());

                if (linha < 0 || linha > 2 || coluna < 0 || coluna > 2)
                {
                    Console.WriteLine("Posição inválida!");
                    continue;
                }

                if (tabuleiro[linha, coluna] != ' ')
                {
                    Console.WriteLine("Posição ocupada!");
                    continue;
                }

                tabuleiro[linha, coluna] = jogadorAtual;

                if (VerificarVitoria(jogadorAtual))
                {
                    MostrarTabuleiro();
                    Console.WriteLine($"\nJogador {jogadorAtual} venceu!");
                    break;
                }

                if (TabuleiroCompleto())
                {
                    MostrarTabuleiro();
                    Console.WriteLine("\nEmpate!");
                    break;
                }

                jogadorAtual = jogadorAtual == 'X' ? 'O' : 'X';
            }
            catch (Exception e)
            {
                Console.WriteLine($"Erro: {e.Message}");
            }
        }
    }
}