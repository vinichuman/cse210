using System;

// CRIATIVIDADE:
// 1. Mantém um registro de quantas vezes cada atividade foi realizada durante a sessão e exibe um resumo no menu e ao sair.

class Program
{
    static void Main(string[] args)
    {
        int totalRespiracao = 0;
        int totalReflexao = 0;
        int totalListagem = 0;
        bool executando = true;

        while (executando)
        {
            Console.Clear();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine($"  1. Iniciar atividade de respiração (Concluídas: {totalRespiracao})");
            Console.WriteLine($"  2. Iniciar atividade de reflexão (Concluídas: {totalReflexao})");
            Console.WriteLine($"  3. Iniciar atividade de listagem (Concluídas: {totalListagem})");
            Console.WriteLine("  4. Sair");
            Console.Write("Selecione uma opção do menu: ");

            string escolha = Console.ReadLine();

            if (escolha == "1")
            {
                AtividadeRespiracao respiracao = new AtividadeRespiracao();
                respiracao.Executar();
                totalRespiracao++;
            }
            else if (escolha == "2")
            {
                AtividadeReflexao reflexao = new AtividadeReflexao();
                reflexao.Executar();
                totalReflexao++;
            }
            else if (escolha == "3")
            {
                AtividadeListagem listagem = new AtividadeListagem();
                listagem.Executar();
                totalListagem++;
            }
            else if (escolha == "4")
            {
                executando = false;
                Console.WriteLine($"\nResumo da sessão: {totalRespiracao + totalReflexao + totalListagem} atividades concluídas. Até breve!");
            }
        }
    }
}