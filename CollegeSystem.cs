namespace CollegeSystem;

class Program
{
    static void Main()
    {
        GerenciadorDeEstudantes estudantes = new("Sistema de Alunos");

        Console.Write("Digite o nome do aluno: ");
        string nome = Console.ReadLine()!;

        int idade;
        Console.Write("Digite a idade do aluno: ");

        while (!int.TryParse(Console.ReadLine(), out idade) || idade <= 0)
        {
            Console.Write("Idade inválida! Digite novamente: ");
        }

        Console.WriteLine("Cursos disponíveis:");
        foreach (var curso in Cursos.Disponiveis)
        {
            Console.WriteLine($"{curso.Key} - {curso.Value}");
        }

        Console.Write("Escolha o número do curso: ");
        string? nomeCurso;
        while (true)
        {
            string? entrada = Console.ReadLine();
            if (entrada is null) return;

            if (int.TryParse(entrada, out int id) &&
                Cursos.Disponiveis.TryGetValue(id, out nomeCurso))
            {
                break;
            }

            Console.Write("Curso inválido! Tente novamente: ");
        }

        Aluno aluno = new()
        {
            Nome = nome,
            Idade = idade,
            Matricula = estudantes.GenerateMatricula(),
            Curso = nomeCurso
        };

        estudantes.AdicionarAluno(aluno);
        estudantes.ExibirAlunos();
    }
}