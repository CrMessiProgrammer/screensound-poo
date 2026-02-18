class Banda
{
    private List<Album> albums = new List<Album>();

    // Construtor da classe Musica
    public Banda(string nome)
    {
        // Atribui o valor do parâmetro 'nome' à propriedade 'Nome' da classe Musica.
        Nome = nome;
    }

    // No c# quando usamos somente a opção de leitura (get), obrigatoriamente
    // é preciso inicializar esse valor no construtor da classe, ou tem que
    // fornecer um valor diretamente na declaração da propriedade
    // (Ex: public string Nome { get; } = "Valor Padrão";).
    // Isso garante que a propriedade seja inicializada e tenha um valor
    // válido, mesmo que seja somente leitura.
    public string Nome { get; }

    public void AdicionarAlbum(Album album)
    {
        albums.Add(album);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia da banda {Nome}:");
        foreach (var album in albums)
        {
            Console.WriteLine($"- {album.Nome} ({album.DuracaoHoras}h {album.DuracaoMinutos}m {album.DuracaoSegundos}s)");
        }
    }
}