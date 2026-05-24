class ContaBancaria {
    public ContaBancaria(string numeroConta, double saldo) {
        NumeroConta = numeroConta;
        Saldo = saldo;
    }

    public string NumeroConta { get; set; }
    public double Saldo { get; set; }

    public void AdicionaValorNoSaldo(double valor) {
        Saldo += valor;
    }

    public void Exibir() {
        Console.WriteLine($"Conta: {NumeroConta} \nSaldo atual: {Saldo:N2}");
    }
}