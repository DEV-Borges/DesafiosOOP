class Produto{


    public Produto(string nome, int quantidadeInicial) {
        Nome = nome;
        QuantidadeInicial = quantidadeInicial;
        quantidadeEstoque = quantidadeInicial;
    }

    private int quantidadeEstoque;
    public string Nome { get; set; }
    public int QuantidadeInicial { get; set; }

    public void retirar(int quantidade) {
        if (quantidade <= quantidadeEstoque) {
            quantidadeEstoque -= quantidade;
            Console.WriteLine($"Retirada de {quantidade} unidades realizada com sucesso.");

        } else {
            Console.WriteLine($"Erro: Estoque insuficiente para retirada de {quantidade} unidades.");

        }
    }

    public void Exibir() {
        Console.WriteLine($"Produto: {Nome} \nEstoque: {quantidadeEstoque}");
    }

}