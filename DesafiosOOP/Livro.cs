class Livro {

    public string Titulo { get; set; }
    public string Autor { get; set; }

    
    public void Exibir() {
        Console.WriteLine($"Titulo: {Titulo} \nAutor: {Autor}");    
    }

}