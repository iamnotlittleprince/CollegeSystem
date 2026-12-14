namespace CollegeSystem;

static class Cursos
{
    public static IReadOnlyDictionary<int, string> Disponiveis { get; } = new Dictionary<int, string>
    {
        { 1, "Engenharia de Software" },
        { 2, "Engenharia da Computação" },
        { 3, "Ciência da Computação" },
        { 4, "Redes de Computadores" },
        { 5, "Análise e Desenvolvimento de Sistemas" },
        { 6, "Banco de Dados" },
        
    };
}
