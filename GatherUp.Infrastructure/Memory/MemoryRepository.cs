using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.Memory
{
    public class MemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly List<T> _items = new List<T>();

        public void Add(T entity) => _items.Add(entity);

        public T? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

        public IEnumerable<T> GetAll() => _items;

        public void Update(T entity)
        {
            var index = _items.FindIndex(x => x.Id == entity.Id);
            if (index >= 0) _items[index] = entity;
        }

        public void Delete(int id) => _items.RemoveAll(x => x.Id == id);
    }
}
