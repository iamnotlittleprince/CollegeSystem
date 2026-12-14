namespace CollegeSystem;

class GerenciadorDeEstudantes
{
    private Dictionary<int, Aluno> alunos = new();
    public string Nome { get; }

    private int MatriculaCounter = 1;

    public int GenerateMatricula()
    {
        return MatriculaCounter++;
    }

    public GerenciadorDeEstudantes(string nome)
    {
        Nome = nome;
    }

    public void AdicionarAluno(Aluno aluno)
    {
        alunos.Add(aluno.Matricula, aluno);
    }

    public void ExibirAlunos()
    {
        Console.WriteLine($"Alunos do sistema {Nome}:");
        foreach (var aluno in alunos.Values)
        {
            Console.WriteLine($"Nome: {aluno.Nome}");
            Console.WriteLine($"Idade: {aluno.Idade}");
            Console.WriteLine($"Matrícula: {aluno.Matricula}");
            Console.WriteLine($"Curso: {aluno.Curso}");
            Console.WriteLine();
        }
    }

    public void BuscarAluno(int matricula)
{
    if (alunos.TryGetValue(matricula, out Aluno? aluno))
    {
        Console.WriteLine($"Nome: {aluno.Nome}");
        Console.WriteLine($"Idade: {aluno.Idade}");
        Console.WriteLine($"Matrícula: {aluno.Matricula}");
        Console.WriteLine($"Curso: {aluno.Curso}");
    }
    else
    {
        Console.WriteLine("Aluno não encontrado!");
    }
}
}