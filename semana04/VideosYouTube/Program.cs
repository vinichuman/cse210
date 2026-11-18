using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Lista dos vídeos
        List<Video> videos = new List<Video>();

        // ----- Vídeo 1 -----
        Video video1 = new Video("Como aprender C# do zero", "Canal Programador Iniciante", 600);
        video1.AdicionarComentario(new comentario("Ana", "Explicação muito clara, obrigada!"));
        video1.AdicionarComentario(new comentario("Bruno", "Finalmente entendi o que é uma classe."));
        video1.AdicionarComentario(new comentario("Carla", "Faz um vídeo sobre listas, por favor."));
        videos.Add(video1);

        // ----- Vídeo 2 -----
        Video video2 = new Video("Receita de pão de queijo", "Cozinha da Vovó", 420);
        video2.AdicionarComentario(new comentario("Diego", "Fiz hoje e ficou ótimo!"));
        video2.AdicionarComentario(new comentario("Elisa", "Posso usar polvilho azedo?"));
        video2.AdicionarComentario(new comentario("Fábio", "Melhor receita que já vi."));
        video2.AdicionarComentario(new comentario("Gabi", "Minha família adorou."));
        videos.Add(video2);

        // ----- Vídeo 3 -----
        Video video3 = new Video("Melhores gols da semana", "Futebol Total", 315);
        video3.AdicionarComentario(new comentario("Henrique", "Que golaço o segundo!"));
        video3.AdicionarComentario(new comentario("Isabela", "Faltou o gol de bicicleta."));
        video3.AdicionarComentario(new comentario("João", "Assisto toda semana."));
        videos.Add(video3);

        // ----- Vídeo 4 -----
        Video video4 = new Video("Dicas para estudar melhor", "Estudo Fácil", 480);
        video4.AdicionarComentario(new comentario("Karina", "A técnica Pomodoro me ajudou muito."));
        video4.AdicionarComentario(new comentario("Lucas", "Vou testar essas dicas amanhã."));
        video4.AdicionarComentario(new comentario("Marina", "Conteúdo muito útil!"));
        videos.Add(video4);

        // Mostra as informações de cada vídeo
        foreach (Video video in videos)
        {
            video.ExibirInformacoes();
        }
    }
}
