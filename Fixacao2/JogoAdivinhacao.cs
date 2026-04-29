using System;

class JogoAdivinhacao
{
    public void Jogar()
    {
        Random random = new Random();
        int numeroSecreto = random.Next(0, 101);
        int tentativas = 10;

        Console.WriteLine("Adivinhe um número entre 0 e 100!");
        Console.WriteLine($"Você tem {tentativas} tentativas.\n");

        for (int i = 1; i <= tentativas; i++)
        {
            try
            {
                Console.Write($"Tentativa {i}: ");
                int palpite = Convert.ToInt32(Console.ReadLine());

                if (palpite == numeroSecreto)
                {
                    Console.WriteLine("Parabéns! Você acertou!");
                    return;
                }
                else if (palpite < numeroSecreto)
                    Console.WriteLine("Muito baixo!");
                else
                    Console.WriteLine("Muito alto!");
            }
            catch
            {
                Console.WriteLine("Digite um número válido!");
                i--;
            }
        }

        Console.WriteLine($"\nGame Over! O número era {numeroSecreto}");
    }
}