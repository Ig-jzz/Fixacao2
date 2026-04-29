using System;
using System.Collections.Generic;

class Funcionario
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public double SalarioBruto { get; set; }
    public int AnosEmpresa { get; set; }

    public double CalcularSalarioLiquido()
    {
        double desconto = SalarioBruto * 0.10;
        double bonus = AnosEmpresa > 5 ? 200 : 0;
        return SalarioBruto - desconto + bonus;
    }

    public void Executar()
    {
        List<Funcionario> lista = new List<Funcionario>();

        while (true)
        {
            Console.Write("Nome (sair): ");
            string nome = Console.ReadLine();
            if (nome.ToLower() == "sair") break;

            Console.Write("Idade: ");
            int idade = Convert.ToInt32(Console.ReadLine());

            Console.Write("Salário: ");
            double sal = Convert.ToDouble(Console.ReadLine());

            Console.Write("Anos empresa: ");
            int anos = Convert.ToInt32(Console.ReadLine());

            lista.Add(new Funcionario
            {
                Nome = nome,
                Idade = idade,
                SalarioBruto = sal,
                AnosEmpresa = anos
            });
        }

        foreach (var f in lista)
        {
            Console.WriteLine($"\n{f.Nome} - Líquido: {f.CalcularSalarioLiquido():F2}");
        }
    }
}