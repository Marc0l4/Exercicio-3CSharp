using System;

class Program
{
    static void Main()
    {
        Extrato();
    }

    static void Extrato()
    {
        Console.Write("Digite o preço do produto: ");
        decimal preco = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Digite a quantidade: ");
        int qnt = int.Parse(Console.ReadLine() ?? "0");
        decimal total = preco * qnt;
        Console.WriteLine($"O total a pagar é: R${total:F2}");
    }
}