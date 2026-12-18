using EM.Domain.Enumeradores;
using EM.Domain.Interfaces;

namespace EM.Domain.Entidades
{
    public class Aluno : IEntidade, IEquatable<Aluno>
    {
        public int Matricula { get; set; }
        public int Id => Matricula;
        public string Nome { get; set; } = string.Empty;
        public string? CPF { get; set; }
        public DateTime Nascimento { get; set; }    
        public EnumeradorSexo Sexo { get; set; }

        public bool Equals(Aluno? other) => other is not null && Matricula == other.Matricula;

        public override bool Equals(object? obj) => obj is Aluno aluno && Equals(aluno);

        public override int GetHashCode() => Matricula.GetHashCode();

        public override string ToString() => $"{Matricula} - {Nome}";

    }
}
