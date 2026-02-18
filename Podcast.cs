class Podcast
{
    private List<Episodio> episodios = new();
    public Podcast(string nome, string host)
    {
        Nome = nome;
        Host = host;
    }

    public string Nome { get; }
    public string Host { get; }
    public int TotalEpisodios => episodios.Count; // Propriedade somente leitura que retorna a contagem de episódios na lista

    public void AdicionarEpisodio(Episodio episodio)
    {
        episodios.Add(episodio);
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Podcast: {Nome} apresentado por {Host}\n");

        // Exibe os detalhes de cada episódio, ordenados por ordem de lançamento
        // OrderBy é um método de extensão LINQ que ordena os elementos de uma coleção com base em uma chave especificada (neste caso, a propriedade Ordem do episódio)
        // Usamos tudo isso junto do Lambda 'e => e.Ordem' para indicar que queremos ordenar os episódios com base na propriedade Ordem de cada episódio
        foreach (Episodio episodio in episodios.OrderBy(e => e.Ordem))
        {
            Console.WriteLine(episodio.Resumo);
        }
        Console.WriteLine($"\nTotal de Episódios: {TotalEpisodios}");
    }
}