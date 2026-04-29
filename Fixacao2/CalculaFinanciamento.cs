using System;

class CalculaFinanciamento
{
    public void Calcular()
    {
        try
        {
            Console.Write("Valor do veículo: R$ ");
            double valor = Convert.ToDouble(Console.ReadLine());

            Console.Write("Número de parcelas: ");
            int parcelas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Taxa mensal (%): ");
            double taxa = Convert.ToDouble(Console.ReadLine()) / 100;

            double valorParcela = valor * (taxa * Math.Pow(1 + taxa, parcelas))
                                / (Math.Pow(1 + taxa, parcelas) - 1);

            double totalPago = valorParcela * parcelas;

            Console.WriteLine($"\nValor da parcela: R$ {valorParcela:F2}");
            Console.WriteLine($"Total pago: R$ {totalPago:F2}");
            Console.WriteLine($"Juros pagos: R$ {(totalPago - valor):F2}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Erro: {e.Message}");
        }
    }
}