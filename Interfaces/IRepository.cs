using System.Collections.Generic;

namespace WordProject.Interfaces
{
    internal interface IRepository<T,K> where T : class
    {
        List<T> GetAll();
        T? GetById(K id);
        void Add(T item);
        bool Remove(K id);
    }
}