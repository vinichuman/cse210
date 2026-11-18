using System;

class Program
{
    static void Main(string[] args)
    {
        // ----- Pedido 1: cliente nos EUA (frete $5) -----
        Endereco endereco1 = new Endereco("123 Main Street", "Rexburg", "Idaho", "EUA");
        Cliente cliente1 = new Cliente("John Smith", endereco1);

        Pedido pedido1 = new Pedido(cliente1);
        pedido1.AdicionarProduto(new Produto("Caderno", "P001", 3.00, 5));
        pedido1.AdicionarProduto(new Produto("Caneta", "P002", 1.50, 10));
        pedido1.AdicionarProduto(new Produto("Mochila", "P003", 40.00, 1));

        Console.WriteLine(pedido1.ObterEtiquetaEmbalagem());
        Console.WriteLine(pedido1.ObterEtiquetaEnvio());
        Console.WriteLine($"Preço total: ${pedido1.ObterPrecoTotal()}");
        Console.WriteLine("----------------------------------");

        // ----- Pedido 2: cliente fora dos EUA (frete $35) -----
        Endereco endereco2 = new Endereco("Rua Celso Garcia, 500", "São Paulo", "SP", "Brasil");
        Cliente cliente2 = new Cliente("Maria Souza", endereco2);

        Pedido pedido2 = new Pedido(cliente2);
        pedido2.AdicionarProduto(new Produto("Fone de ouvido", "P004", 25.00, 2));
        pedido2.AdicionarProduto(new Produto("Mouse", "P005", 15.00, 1));

        Console.WriteLine(pedido2.ObterEtiquetaEmbalagem());
        Console.WriteLine(pedido2.ObterEtiquetaEnvio());
        Console.WriteLine($"Preço total: ${pedido2.ObterPrecoTotal()}");
    }
}