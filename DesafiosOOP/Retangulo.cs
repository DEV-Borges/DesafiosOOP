class Retangulo{
    public Retangulo(int altura, int largura) {
        Altura = altura;
        Largura = largura;
    }

    public int Altura { get; set; }
    public int Largura { get; set; }

    public void CalculaAltura() {
        Console.WriteLine($"Área do Retângulo: {Altura * Largura}");       
    }

}