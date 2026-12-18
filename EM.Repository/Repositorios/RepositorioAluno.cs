
using System.Globalization;
using FirebirdSql.Data.FirebirdClient;
using EM.Domain.Entidades;
using EM.Domain.Enumeradores;
using EM.Repository.Conexao;

namespace EM.Repository.Repositorios
{
    public class RepositorioAluno : RepositorioAbstrato<Aluno>
    {
        public RepositorioAluno(FirebirdConnectionFactory factory)
            : base(factory)
        {
        }

        // Converte os dados do banco em um objeto Aluno
        private Aluno MapearAluno(FbDataReader reader)
        {
            int nascimento = Convert.ToInt32(reader["NASCIMENTO"]);

            if (!DateTime.TryParseExact(
                nascimento.ToString(),
                "yyyyMMdd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dataNascimento))
            {
                throw new FormatException(
                    "Data de nascimento inválida no banco de dados.");
            }

            short sexo = Convert.ToInt16(reader["SEXO"]);

            if (!Enum.IsDefined(typeof(EnumeradorSexo), sexo))
            {
                throw new FormatException(
                    "Valor de sexo inválido no banco de dados.");
            }

            return new Aluno
            {
                Matricula = Convert.ToInt32(reader["MATRICULA"]),
                Nome = reader["NOME"].ToString()!,
                CPF = reader["CPF"] == DBNull.Value
                    ? null
                    : reader["CPF"].ToString()?.Trim(),
                Nascimento = dataNascimento,
                Sexo = (EnumeradorSexo)sexo
            };
        }

        // Consulta aluno pela matrícula
        public Aluno? GetByMatricula(int matricula)
        {
            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                "SELECT MATRICULA, NOME, CPF, NASCIMENTO, SEXO " +
                "FROM TBALUNO WHERE MATRICULA = @MATRICULA";

            comando.Parameters.AddWithValue("@MATRICULA", matricula);

            using var reader = comando.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapearAluno(reader);
        }

        // Cadastra um aluno
        public override void Add(Aluno objeto)
        {
            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                @"INSERT INTO TBALUNO
                (MATRICULA, NOME, CPF, NASCIMENTO, SEXO)
                VALUES
                (@MATRICULA, @NOME, @CPF, @NASCIMENTO, @SEXO)";

            comando.Parameters.AddWithValue(
                "@MATRICULA", objeto.Matricula);

            comando.Parameters.AddWithValue(
                "@NOME", objeto.Nome);

            comando.Parameters.AddWithValue(
                "@CPF", NormalizarCPF(objeto.CPF) is string cpf
                    ? cpf
                    : DBNull.Value);

            comando.Parameters.AddWithValue(
                "@NASCIMENTO", ConverterNascimento(objeto.Nascimento));

            comando.Parameters.AddWithValue(
                "@SEXO", (short)objeto.Sexo);

            comando.ExecuteNonQuery();
        }

        // Atualiza os dados do aluno
        public override void Update(Aluno objeto)
        {
            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                @"UPDATE TBALUNO SET
                    NOME = @NOME,
                    CPF = @CPF,
                    NASCIMENTO = @NASCIMENTO,
                    SEXO = @SEXO
                  WHERE MATRICULA = @MATRICULA";

            comando.Parameters.AddWithValue(
                "@MATRICULA", objeto.Matricula);

            comando.Parameters.AddWithValue(
                "@NOME", objeto.Nome);

            comando.Parameters.AddWithValue(
                "@CPF", NormalizarCPF(objeto.CPF) is string cpf
                    ? cpf
                    : DBNull.Value);

            comando.Parameters.AddWithValue(
                "@NASCIMENTO", ConverterNascimento(objeto.Nascimento));

            comando.Parameters.AddWithValue(
                "@SEXO", (short)objeto.Sexo);

            if (comando.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException(
                    "Aluno não encontrado para atualização.");
            }
        }

        // Remove um aluno pela matrícula
        public override void Remove(Aluno objeto)
        {
            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                "DELETE FROM TBALUNO WHERE MATRICULA = @MATRICULA";

            comando.Parameters.AddWithValue(
                "@MATRICULA", objeto.Matricula);

            if (comando.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException(
                    "Aluno não encontrado para exclusão.");
            }
        }

        // Retorna todos os alunos cadastrados
        public override IEnumerable<Aluno> GetAll()
        {
            var alunos = new List<Aluno>();

            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                @"SELECT MATRICULA, NOME, CPF, NASCIMENTO, SEXO
                  FROM TBALUNO
                  ORDER BY NOME";

            using var reader = comando.ExecuteReader();

            while (reader.Read())
            {
                alunos.Add(MapearAluno(reader));
            }

            return alunos;
        }

        // Pesquisa alunos pelo nome
        public IEnumerable<Aluno> GetByContendoNoNome(string nome)
        {
            var alunos = new List<Aluno>();

            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                @"SELECT MATRICULA, NOME, CPF, NASCIMENTO, SEXO
                  FROM TBALUNO
                  WHERE NOME LIKE @NOME ESCAPE '\'
                  ORDER BY NOME";

            // Trata caracteres especiais do LIKE
            string nomeTratado = nome
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");

            comando.Parameters.AddWithValue(
                "@NOME", "%" + nomeTratado + "%");

            using var reader = comando.ExecuteReader();

            while (reader.Read())
            {
                alunos.Add(MapearAluno(reader));
            }

            return alunos;
        }

        // Metodo de obter proximo matricula
        public int ObterProximaMatricula()
        {
            using var conexao = _factory.Create();
            conexao.Open();

            using var comando = conexao.CreateCommand();

            comando.CommandText =
                "SELECT COALESCE(MAX(MATRICULA), 0) + 1 AS PROXIMA_MATRICULA FROM TBALUNO";
            return Convert.ToInt32(comando.ExecuteScalar());
        }

        // Converte DateTime para inteiro AAAAMMDD
        private int ConverterNascimento(DateTime nascimento)
        {
            return int.Parse(
                nascimento.ToString(
                    "yyyyMMdd",
                    CultureInfo.InvariantCulture));
        }

        // Remove pontuação do CPF
        private string? NormalizarCPF(string? cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return null;

            return new string(cpf.Where(char.IsDigit).ToArray());
        }
    }
}
