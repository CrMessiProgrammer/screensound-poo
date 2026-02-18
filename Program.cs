// Essa é a classe principal do programa, onde a execução começa.

// Instanciando a classe Banda e atribuindo um nome à banda.
Banda bandaU2 = new Banda("U2");

// Instanciando a classe Album e atribuindo um nome ao álbum.
Album albumDoU2 = new Album("The Joshua Tree");

// 'new' serve para criar uma nova instância de um objeto.
// Neste caso, estamos criando uma nova instância da classe Musica e atribuindo-a à variável musica1.
// Com isso, podemos acessar os membros da classe Musica através da variável musica1, como por exemplo, definir o nome, artista, duração e disponibilidade da música.
// C# é uma linguagem fortemente tipada, e nesse caso, a variável musica1 é do tipo Musica, o que significa que ela pode armazenar apenas objetos do tipo Musica ou de tipos derivados.

// Instanciando a classe Musica e atribuindo valores às suas propriedades
Musica musica1 = new Musica("With or Without You", bandaU2, new Genero("Rock"))
{
    // Maneira de inicializar propriedades que são opcionais no construtor da classe Musica
    Duracao = 271, // duração em segundos
    Disponivel = true
};

Musica musica2 = new Musica("I Still Haven't Found What I'm Looking For", bandaU2, new Genero("Rock"))
{
    // Maneira de inicializar propriedades que são opcionais no construtor da classe Musica
    Duracao = 261, // duração em segundos
    Disponivel = false
};

musica1.ExibirFichaTecnica();
Console.WriteLine("");

musica2.ExibirFichaTecnica();
Console.WriteLine("");

albumDoU2.AdicionarMusica(musica1);
albumDoU2.AdicionarMusica(musica2);

albumDoU2.ExibirMusicasDoAlbum();

bandaU2.AdicionarAlbum(albumDoU2);

Console.WriteLine("");
bandaU2.ExibirDiscografia();

Console.WriteLine("");

Episodio ep1 = new(1, "Introdução ao Podcast", 30);
ep1.AdicionarConvidados("João");
ep1.AdicionarConvidados("Maria");
ep1.AdicionarConvidados("Carlos");
Console.WriteLine(ep1.Resumo);

Episodio ep2 = new(2, "Desenvolvendo Conteúdo do Podcast", 45);
ep2.AdicionarConvidados("Marcelo");
ep2.AdicionarConvidados("Tonho");
ep2.AdicionarConvidados("Roberto");
ep2.AdicionarConvidados("Bruna");
Console.WriteLine(ep2.Resumo);

Console.WriteLine("");

Podcast podcastTech = new("Tech Talks", "Ana");
podcastTech.AdicionarEpisodio(ep1);
podcastTech.AdicionarEpisodio(ep2);
podcastTech.ExibirDetalhes();