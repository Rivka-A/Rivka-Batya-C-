using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    public static class XMLSerializer
    {
        public static void Write<T>(string filePath, T obj) where T : class, new()
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, obj);
            }
        }

        public static T Read<T>(string filePath) where T : class, new()
        {
            var serializer = new XmlSerializer(typeof(T));
            using (var reader = new StreamReader(filePath))
            {
                return (T)serializer.Deserialize(reader)!;
            }
        }
    }
}
