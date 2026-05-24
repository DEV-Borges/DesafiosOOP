





using System;

int contador = 0;
string iniciando = "\nIniciando aplicação";

void FinalizaFuncao() {
    Console.ReadKey();
    Console.Clear();
    contador = 0;
    Menu();
}

int Contador() {
    return contador += 1;
}

Menu();

void Menu() {
    
    int opcao;
    Console.Clear();

    Console.WriteLine($"{Contador()}. Cadastro de livros na biblioteca ");
    Console.WriteLine($"{Contador()}. Emissão de passagem de viagem ");
    Console.WriteLine($"{Contador()}. Criando uma classe conta bancária ");
    Console.WriteLine($"{Contador()}. Gerenciamento de funcionários ");
    Console.WriteLine($"{Contador()}. Representando retângulos e calculando área ");
    Console.WriteLine($"{Contador()}. Validação de acesso a filmes ");
    Console.WriteLine($"{Contador()}. Controle de estoque ");
    Console.WriteLine($"{Contador()}. Representando um pedido de compra ");
    Console.WriteLine($"{Contador()}. Agendamento médico ");
    Console.WriteLine($"{Contador()}. Modelando um produto digital com informações técnicas ");

    Console.Write("\nEscolha uma Opção: ");

    if (!int.TryParse(Console.ReadLine(), out opcao)) {
        Console.WriteLine("Digite apenas os valores das opções Listadas.");
        Thread.Sleep(2000);
        Menu();
    }

    switch (opcao) {

        case 1:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            CadastroDeLivrosNaBiblioteca();
            break;

        case 2:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            EmissãoDePassagemDeViagem();
            break;

        case 3:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            CriandoUmaClasseContaBancaria();
            break;

        case 4:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            GerenciamentoDeFuncionarios();
            break;

        case 5:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            RepresentandoRetangulosCalculandoArea();
            break;

        case 6:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            ValidacaoDeAcessoAFilmes();
            break;

        case 7:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            ControleDeEstoque();
            break;

        case 8:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            RepresentandoUmPedidoDeCompra();
            break;

        case 9:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            AgendamentoMedico();
            break;
            

        case 10:
            Console.WriteLine(iniciando);
            Thread.Sleep(2000);
            ModelandoUmProdutoDigitalComInformacoesTecnicas();
            break;

        case 0:
            Console.WriteLine("Saindo...");
            Thread.Sleep(2000);
            break;

        default:
            Console.WriteLine("Digite apenas os valores das opções Listadas.");
            Thread.Sleep(2000);
            Menu();
            break;
    }
}

void ModelandoUmProdutoDigitalComInformacoesTecnicas() {
    Console.Clear();

    InformacaoTecnica info = new InformacaoTecnica(1500, "Windows/Mac");
    ProdutoDigital produto = new ProdutoDigital("Photoshop", 89.99, info);
    produto.ExibirDetalhes();

    FinalizaFuncao();
}

void AgendamentoMedico() {
    Console.Clear();

    Consulta classe = new("João Lima", "Dra. Renata", new DateTime(2025, 5, 20));
    classe.ExibirResumo();
    classe.Reagendar(new DateTime(2025, 5, 25));
    classe.ExibirResumo();

    FinalizaFuncao();
}

void RepresentandoUmPedidoDeCompra() {

    Console.Clear();

    Pedido classe = new ("001", "Ana Silva", "Pendente");
    classe.ExibirPedido();
    classe.AtualizarStatus("Enviado");
    classe.ExibirPedido();

    FinalizaFuncao();

}

void ControleDeEstoque() {
    Console.Clear();

    Produto classe = new("Caneta Azul", 20);
    classe.retirar(5);
    classe.Exibir();
    classe.retirar(30);

    FinalizaFuncao();
}

void ValidacaoDeAcessoAFilmes() {
    Console.Clear();

    Filme classe = new("Matrix",16);
    classe.Exibir(14);
    classe.Exibir(20);

    FinalizaFuncao();
}

void RepresentandoRetangulosCalculandoArea() {
    Console.Clear();

    Retangulo retangulo = new(5,8);
    retangulo.CalculaAltura();

    FinalizaFuncao();
}

void GerenciamentoDeFuncionarios() {
    Console.Clear();

    Funcionario funcionario = new("Carlos Pereira", "Assistente Administrativo");
    funcionario.Promover("Assistente Administrativo");
    funcionario.Promover("Analista de Projetos");

    FinalizaFuncao();
}

void CriandoUmaClasseContaBancaria() {
    Console.Clear();

    ContaBancaria contaBan = new("78901-2",1000.00);
    contaBan.AdicionaValorNoSaldo(500.00);
    contaBan.Exibir();

    FinalizaFuncao();
}

void EmissãoDePassagemDeViagem() {
    Console.Clear();

    Passagem passagem = new("Lucas Souza", "Paris");
    passagem.Exibir();

    FinalizaFuncao();
}

void CadastroDeLivrosNaBiblioteca() {
    Console.Clear();

    Livro livro = new();
    livro.Titulo = "Dom Casmurro";
    livro.Autor = "Machado de Assis";
    livro.Exibir();

    FinalizaFuncao();
}




