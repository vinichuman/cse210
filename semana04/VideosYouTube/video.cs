using System;
using System.Collections.Generic;

// Representa UM vídeo do YouTube.
// Guarda o título, o autor, a duração (em segundos)
// e a lista de comentários do vídeo.
public class Video
{
    private string _titulo;
    private string _autor;
    private int _duracaoEmSegundos;
    private List<comentario> _comentarios = new List<comentario>();

    public Video(string titulo, string autor, int duracaoEmSegundos)
    {
        _titulo = titulo;
        _autor = autor;
        _duracaoEmSegundos = duracaoEmSegundos;
    }

    public void AdicionarComentario(comentario comentario)
    {
        _comentarios.Add(comentario);
    }

    // Retorna quantos comentários o vídeo tem
    public int ObterNumeroDeComentarios()
    {
        return _comentarios.Count;
    }

    // Mostra todas as informações do vídeo e os comentários
    public void ExibirInformacoes()
    {
        Console.WriteLine($"Título: {_titulo}");
        Console.WriteLine($"Autor: {_autor}");
        Console.WriteLine($"Duração: {_duracaoEmSegundos} segundos");
        Console.WriteLine($"Número de comentários: {ObterNumeroDeComentarios()}");
        Console.WriteLine("Comentários:");

        foreach (comentario comentario in _comentarios)
        {
            Console.WriteLine($"  - {comentario.ObterNome()}: {comentario.ObterTexto()}");
        }

        Console.WriteLine();
    }
}