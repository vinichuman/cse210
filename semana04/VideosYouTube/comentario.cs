using System;

// Representa UM comentário deixado em um vídeo.
// Guarda o nome de quem comentou e o texto do comentário.
public class comentario
{
    private string _nome;
    private string _texto;

    public comentario(string nome, string texto)
    {
        _nome = nome;
        _texto = texto;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public string ObterTexto()
    {
        return _texto;
    }
}