class Episodio
{
    private List<string> convidados = new();

    public Episodio(int ordem, string titulo, int duracao)
    {
        Ordem = ordem;
        Titulo = titulo;
        Duracao = duracao;
    }

    public int Ordem { get; }
    public string Titulo { get; }
    public int Duracao { get; }
    public string Resumo => $"Episódio {Ordem}. {Titulo} (Duração: {Duracao} min) \nConvidados: {string.Join(", ", convidados)}";
    // Esse Join está sendo usado para criar uma string a partir de uma coleção (lista convidados), separando os elementos por vírgula e espaço.

    public void AdicionarConvidados(string convidado)
    {
        convidados.Add(convidado);
    }
}