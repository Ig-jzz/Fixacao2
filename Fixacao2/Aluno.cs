using System;
using System.Collections.Generic;

class Aluno
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public double N1 { get; set; }
    public double N2 { get; set; }
    public double N3 { get; set; }

    public double Media()
    {
        return (N1 + N2 + N3) / 3;
    }

    public string Situacao()
    {
        double m = Media();
        if (m >= 7) return "Aprovado";
        if (m >= 5) return "Recuperação";
        return "Reprovado";
    }

    public void Executar()
    {
        List<Aluno> lista = new List<Aluno>();

        while (true)
        {
            Console.Write("Nome (sair): ");
            string nome = Console.ReadLine();
            if (nome.ToLower() == "sair") break;

            Console.Write("Idade: ");
            int idade = Convert.ToInt32(Console.ReadLine());

            Console.Write("N1: ");
            double n1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("N2: ");
            double n2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("N3: ");
            double n3 = Convert.ToDouble(Console.ReadLine());

            lista.Add(new Aluno
            {
                Nome = nome,
                Idade = idade,
                N1 = n1,
                N2 = n2,
                N3 = n3
            });
        }

        foreach (var a in lista)
        {
            Console.WriteLine($"\n{a.Nome} - Média: {a.Media():F2} - {a.Situacao()}");
        }
    }
}