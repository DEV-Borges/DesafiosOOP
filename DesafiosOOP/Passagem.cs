class Passagem {
    public Passagem(string passageiro, string destino) {
        Passageiro = passageiro;
        Destino = destino;
    }

    public string Passageiro { get; }
    public string Destino { get; }

    public void Exibir() {
        Console.WriteLine($"Passageiro: {Passageiro} \nDestino: {Destino}");
    }

} 