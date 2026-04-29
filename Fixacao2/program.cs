using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Calcular IRPF");
            Console.WriteLine("2 - Jogo de Adivinhação");
            Console.WriteLine("3 - Financiamento");
            Console.WriteLine("4 - Funcionários");
            Console.WriteLine("5 - Alunos");
            Console.WriteLine("6 - Jogo da Velha");
            Console.WriteLine("0 - Sair");

            Console.Write("Escolha: ");
            int op = Convert.ToInt32(Console.ReadLine());

            switch (op)
            {
                case 1:
                    new CalculaIRPF().Calcular();
                    break;
                case 2:
                    new JogoAdivinhacao().Jogar();
                    break;
                case 3:
                    new CalculaFinanciamento().Calcular();
                    break;
                case 4:
                    new Funcionario().Executar();
                    break;
                case 5:
                    new Aluno().Executar();
                    break;
                case 6:
                    new JogoVelha().Jogar();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}