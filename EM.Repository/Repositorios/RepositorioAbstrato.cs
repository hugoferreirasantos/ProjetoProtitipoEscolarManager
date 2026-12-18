using EM.Domain.Interfaces;
using EM.Repository.Conexao;

namespace EM.Repository.Repositorios
{
    public abstract class RepositorioAbstrato<T>
        where T : IEntidade
    {
        protected readonly FirebirdConnectionFactory _factory;

        protected RepositorioAbstrato(
            FirebirdConnectionFactory factory)
        {
            _factory = factory;
        }

        public abstract void Add(T objeto);

        public abstract void Remove(T objeto);

        public abstract void Update(T objeto);

        public abstract IEnumerable<T> GetAll();
    }
}