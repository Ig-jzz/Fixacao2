using System;

class CalculaIRPF
{
    public void Calcular()
    {
        try
        {
            Console.Write("Renda mensal: R$ ");
            double renda = Convert.ToDouble(Console.ReadLine());

            Console.Write("Dependentes: ");
            int dependentes = Convert.ToInt32(Console.ReadLine());

            double deducaoDependentes = dependentes * 189.59;
            double baseCalculo = renda - deducaoDependentes;
            double irpf = 0;
            double deducao = 0;

            if (baseCalculo <= 1903.98)
                irpf = 0;
            else if (baseCalculo <= 2826.65)
            {
                irpf = baseCalculo * 0.075;
                deducao = 142.80;
            }
            else if (baseCalculo <= 3751.05)
            {
                irpf = baseCalculo * 0.15;
                deducao = 354.80;
            }
            else if (baseCalculo <= 4664.68)
            {
                irpf = baseCalculo * 0.225;
                deducao = 636.13;
            }
            else
            {
                irpf = baseCalculo * 0.275;
                deducao = 869.36;
            }

            double irpfFinal = irpf - deducao;
            if (irpfFinal < 0) irpfFinal = 0;

            Console.WriteLine($"IRPF a pagar: R$ {irpfFinal:F2}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erro: {e.Message}");
        }
    }
}