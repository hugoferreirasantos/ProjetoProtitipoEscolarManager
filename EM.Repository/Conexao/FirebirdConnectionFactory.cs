using FirebirdSql.Data.FirebirdClient;


namespace EM.Repository.Conexao
{
    public class FirebirdConnectionFactory
    {
        private readonly string _connectionString;
        public FirebirdConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public FbConnection Create() =>
                new FbConnection(_connectionString);
    }

}
