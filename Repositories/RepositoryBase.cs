using System.Collections.Generic;
using WordProject.Interfaces;

namespace WordProject.Repositories
{
    internal abstract class RepositoryBase<T,K> : IRepository<T,K> where T : class
    {
        protected readonly List<T> Items;

        protected RepositoryBase()
        {
            Items = new List<T>();
        }

        protected RepositoryBase(IEnumerable<T> items)
        {
            Items = new List<T>(items);
        }

        public List<T> GetAll()
        {
            return Items;
        }

        public abstract T? GetById(K id);

        public virtual void Add(T item)
        {
            Items.Add(item);
        }

        public abstract bool Remove(K id);
    }
}