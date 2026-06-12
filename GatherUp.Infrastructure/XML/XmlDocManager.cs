using System.Xml.Linq;

namespace GatherUp.Infrastructure.XML
{
    public static class XmlDocManager
    {
        public static XDocument LoadOrCreate(string filePath, string rootName)
        {
            if (File.Exists(filePath))
                return XDocument.Load(filePath);

            var doc = new XDocument(new XElement(rootName));
            doc.Save(filePath);
            return doc;
        }

        public static void AddElement(string filePath, string rootName, XElement element)
        {
            var doc = LoadOrCreate(filePath, rootName);
            doc.Root!.Add(element);
            doc.Save(filePath);
        }

        public static XElement? FindById(string filePath, string elementName, int id)
        {
            if (!File.Exists(filePath))
                return null;

            var doc = XDocument.Load(filePath);
            return doc.Root!
                      .Elements(elementName)
                      .FirstOrDefault(e => (int?)e.Attribute("Id") == id);
        }

        public static void Save(XDocument doc, string filePath)
        {
            doc.Save(filePath);
        }
    }
}
