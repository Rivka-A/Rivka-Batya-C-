using GatherUp.Core.Interfaces;

namespace GatherUp.Infrastructure.Data.Memory;

public class MemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly List<T> _items = new List<T>();

    public void Add(T entity)
    {
        _items.Add(entity);
    }

    public T? GetById(int id)
    {
        return _items.FirstOrDefault(item => item.Id == id);
    }

    public IEnumerable<T> GetAll()
    {
        return _items;
    }

    public void Update(T entity)
    {
        var existingItem = GetById(entity.Id);
        if (existingItem != null)
        {
            var index = _items.IndexOf(existingItem);
            _items[index] = entity;
        }
    }

    public void Delete(int id)
    {
        var item = GetById(id);
        if (item != null)
        {
            _items.Remove(item);
        }
    }
}