class Musica
{
    // Construtor da classe Musica, que é um método especial usado para criar e inicializar objetos da classe.
    // Ele recebe parâmetros para definir os atributos da música no momento da criação do objeto.
    public Musica(string nome, Banda artista, Genero genero)
    {
        // Atribui o valor do parâmetro 'nome' à propriedade 'Nome' da classe Musica.
        Nome = nome;
        Artista = artista;
        Genero = genero;
    }

    // Atributos da classe Musica, representando as características de uma música.
    // Propriedade auto-implementada para o nome da música, permitindo que seja lida e escrita.
    public string Nome { get; }
    public Banda Artista { get; } // Propriedade somente leitura para o artista da música, que é do tipo Banda. Isso significa que o artista só pode ser definido no momento da criação da música e não pode ser alterado posteriormente.
    public int Duracao {  get; set; }
    public bool Disponivel {  get; set; } // Propriedade auto-implementada para indicar se a música está disponível no plano.
    public Genero Genero { get; } // Propriedade auto-implementada para o gênero da música.

    // '=>' realiza lambda expression, que é uma forma concisa de definir uma propriedade somente leitura (get) que retorna uma string formatada com o nome e o artista da música.
    public string DescricaoResumidaDaMusica => $"A música {Nome} pertence à {Artista}";

    // Forma menos usada, mas equivalente à expressão lambda acima, onde a propriedade é definida com um bloco de código que retorna a string formatada.
    // public string DescricaoResumidaDaMusica
    // { 
    //     get
    //     {
    //         return $"A música {Nome} pertence à {Artista}";
    //     }
    // } // Propriedade somente leitura que retorna o nome completo da música, combinando o nome e o artista.



    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista.Nome}");
        Console.WriteLine($"Duração: {Duracao}");
        Console.WriteLine($"Gênero: {Genero.Nome}");
        if (Disponivel)
        {
            Console.WriteLine($"Disponível no plano.");
        }
        else
        {
            Console.WriteLine($"Adquira o plano Plus+.");
        }
    }

    // Maneira de exibir a ficha técnica da música,
    // onde os parâmetros são passados para definir os atributos da música.
    /*
    public void ExibirFichaTecnica(string nome, string artista, int duracao, bool disponivel)
    {
        this.nome = nome;
        this.artista = artista;
        this.duracao = duracao;
        this.disponivel = disponivel;
    }
    */
}