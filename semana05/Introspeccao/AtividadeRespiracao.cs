using System;

public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao() : base(
        "Atividade de Respiração",
        "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime fim = DateTime.Now.AddSeconds(ObterDuracao());
        while (DateTime.Now < fim)
        {
            Console.Write("\n\nInspire...");
            ExibirContagemRegressiva(4);

            if (DateTime.Now >= fim) break;

            Console.Write("\nExpire...");
            ExibirContagemRegressiva(6);
        }

        ExibirMensagemFinal();
    }
}