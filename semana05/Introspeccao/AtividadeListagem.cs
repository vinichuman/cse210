using System;
using System.Collections.Generic;

public class AtividadeListagem : Atividade
{
    private List<string> _comandos = new List<string>
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou esta semana?",
        "Quando você sentiu o Espírito Santo neste mês?",
        "Quem são alguns dos seus heróis pessoais?"
    };

    public AtividadeListagem() : base(
        "Atividade de Listagem",
        "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Random aleatorio = new Random();
        string comando = _comandos[aleatorio.Next(_comandos.Count)];

        Console.WriteLine("\nListe o máximo de respostas que puder para o seguinte comando:\n");
        Console.WriteLine($" --- {comando} ---\n");
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);
        Console.WriteLine();

        List<string> itens = new List<string>();
        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());

        while (DateTime.Now < fim)
        {
            Console.Write("> ");
            string entrada = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                itens.Add(entrada);
            }
        }

        Console.WriteLine($"\nVocê listou {itens.Count} itens!");
        ExibirMensagemFinal();
    }
}