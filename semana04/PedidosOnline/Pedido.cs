using System;
using System.Collections.Generic;

public class Pedido
{
    private List<Produto> _produtos = new List<Produto>();
    private Cliente _cliente;

    public Pedido(Cliente cliente)
    {
        _cliente = cliente;
    }

    public void AdicionarProduto(Produto produto)
    {
        _produtos.Add(produto);
    }

    // Soma o custo de cada produto e o frete
    public double ObterPrecoTotal()
    {
        double total = 0;

        foreach (Produto produto in _produtos)
        {
            total += produto.ObterCustoTotal();
        }

        if (_cliente.MoraNosEUA())
        {
            total += 5;
        }
        else
        {
            total += 35;
        }

        return total;
    }

    // Lista o nome e o ID de cada produto
    public string ObterEtiquetaEmbalagem()
    {
        string etiqueta = "ETIQUETA DE EMBALAGEM\n";

        foreach (Produto produto in _produtos)
        {
            etiqueta += $"{produto.ObterNome()} (ID: {produto.ObterId()})\n";
        }

        return etiqueta;
    }

    // Mostra o nome e o endereço do cliente
    public string ObterEtiquetaEnvio()
    {
        string etiqueta = "ETIQUETA DE ENVIO\n";
        etiqueta += _cliente.ObterNome() + "\n";
        etiqueta += _cliente.ObterEndereco().ObterEnderecoCompleto() + "\n";

        return etiqueta;
    }
}