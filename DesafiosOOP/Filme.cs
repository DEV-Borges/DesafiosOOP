class Filme {
    public Filme(string titulo, int classificacaoEtaria) {
        Titulo = titulo;
        ClassificacaoEtaria = classificacaoEtaria;
    }

    public string Titulo { get; set; }
    public int ClassificacaoEtaria { get; set; }


    public bool PodeAssistir(int idade) {
        if (idade >= ClassificacaoEtaria) {
            return true;
        } else {
            return false;
        }
    }

    public void Exibir(int idade) {
        if (PodeAssistir(idade)) {
            Console.WriteLine($"Usuário com {idade} anos pode assistir ao filme Matrix.");

        } else {
            Console.WriteLine($"Usuário com {idade} anos não pode assistir ao filme Matrix.");

        }

        
    }



}