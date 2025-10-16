
using System;

class Exercicio01
{
    static void Main()
    {
        Console.Write("Digite o valor da compra: ");
        double valor = double.Parse(Console.ReadLine());

        Console.Write("Digite o valor do cupom de desconto (em reais): ");
        double desconto = double.Parse(Console.ReadLine());

        double total = CalcularTotal(valor, desconto);
        Console.WriteLine($"Compra finalizada! O total é de R$ {total}");
    }

    static double CalcularTotal(double valor, double desconto)
    {
        return valor - desconto;
    }
}

