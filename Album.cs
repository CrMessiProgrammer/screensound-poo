class Album
{
    private List<Musica> musicas = new List<Musica>();

    public Album(string nome)
    {
        Nome = nome;
    }

    public string Nome { get; }
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);
    public int DuracaoHoras => DuracaoTotal / 3600; // Duração total em horas
    public int DuracaoMinutos => DuracaoTotal / 60; // Duração total em minutos
    public int DuracaoSegundos => DuracaoTotal % 60; // Duração total em segundos

    public void AdicionarMusica(Musica musica)
    {
        // Lógica para adicionar a música ao álbum
        musicas.Add(musica);
    }

    public void ExibirMusicasDoAlbum()
    {
        Console.WriteLine($"Álbum: {Nome}");
        Console.WriteLine($"Duração Total: {DuracaoTotal} segundos ({DuracaoHoras}h {DuracaoMinutos}m {DuracaoSegundos}s)");
        Console.WriteLine("Músicas:");
        foreach (var musica in musicas)
        {
            Console.WriteLine($"- {musica.Nome} por {musica.Artista} ({musica.Duracao} segundos)");
        }
    }
}