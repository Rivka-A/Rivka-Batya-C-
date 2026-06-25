using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.XML
{
    public class XmlRepository<T> : IRepository<T> where T : class, IEntity, new()
    {
        private readonly string _filePath;

        public XmlRepository(string folderPath)
        {
            _filePath = Path.Combine(folderPath, typeof(T).Name + ".xml");
        }

        private List<T> LoadAll()
        {
            if (!File.Exists(_filePath))
                return new List<T>();
            return XMLSerializer.Read<List<T>>(_filePath);
        }

        private void SaveAll(List<T> items)
        {
            XMLSerializer.Write(_filePath, items);
        }

        public void Add(T entity)
        {
            var items = LoadAll();
            if (items.Any(x => x.Id == entity.Id))
                throw new GatherUp.Core.Exceptions.DuplicateEntityException(typeof(T).Name, entity.Id.ToString());
            items.Add(entity);
            SaveAll(items);
        }

        public T? GetById(int id)
        {
            return LoadAll().FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<T> GetAll()
        {
            return LoadAll();
        }

        public void Update(T entity)
        {
            var items = LoadAll();
            var index = items.FindIndex(x => x.Id == entity.Id);
            if (index < 0)
                throw new GatherUp.Core.Exceptions.NotFoundException(typeof(T).Name, entity.Id);
            items[index] = entity;
            SaveAll(items);
        }

        public void Delete(int id)
        {
            var items = LoadAll();
            var removed = items.RemoveAll(x => x.Id == id);
            if (removed == 0)
                throw new GatherUp.Core.Exceptions.NotFoundException(typeof(T).Name, id);
            SaveAll(items);
        }
    }
}
