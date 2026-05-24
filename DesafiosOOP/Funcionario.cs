class Funcionario {
    public Funcionario(string nome, string cargo) {
        Nome = nome;
        Cargo = cargo;
    }

    public string Nome { get; set; }
    public string Cargo { get; set; }

    public void Promover(string cargoNovo) {

        if (cargoNovo != Cargo) {
            Cargo = cargoNovo;
            Console.WriteLine("Novo cargo cadastrado com sucesso.");
            Console.WriteLine("--- Após promoção ---");
            Console.WriteLine($"Funcionário: {Nome}");
            Console.WriteLine($"Cargo Atual: {Cargo}");
        }
        else {
            Console.WriteLine("A promoção não pode ser para o mesmo cargo.");
        }

    }

}