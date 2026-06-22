using System;
using System.IO;
using System.Xml.Linq;
using GatherUp.Core.DO;
using GatherUp.Core.Exceptions;

namespace GatherUp.Infrastructure.XML
{
    public class ReceiptXmlRepository : XmlRepository<ReceiptDetails>
    {
        private readonly string _filePath;
        private readonly string _receiptsFolder;

        public ReceiptXmlRepository(string folderPath, string receiptsFolder)
            : base(folderPath)
        {
            _filePath = Path.Combine(folderPath, "ReceiptDetails.xml");
            _receiptsFolder = receiptsFolder;

            if (!Directory.Exists(_receiptsFolder))
            {
                Directory.CreateDirectory(_receiptsFolder);
            }
        }

        public new void Add(ReceiptDetails receipt)
        {
            string originalFileName = Path.GetFileName(receipt.FilePath);
            string destPath = Path.Combine(_receiptsFolder, $"{receipt.Id}_{originalFileName}");
            if (File.Exists(receipt.FilePath))
            {
                File.Copy(receipt.FilePath, destPath, overwrite: true);
            }

            var element = new XElement("ReceiptDetails",
                new XAttribute("Id", receipt.Id),
                new XElement("ReceiptNumber", receipt.ReceiptNumber),
                new XElement("Amount", receipt.Amount),
                new XElement("Date", receipt.Date.ToString("o")),
                new XElement("FilePath", destPath)
            );

            XmlDocManager.AddElement(_filePath, "ReceiptDetailsList", element);
        }

        public new ReceiptDetails? GetById(int id)
        {
            var element = XmlDocManager.FindById(_filePath, "ReceiptDetails", id);
            if (element == null)
                return null;

            return new ReceiptDetails
            {
                Id = id,
                ReceiptNumber = (string?)element.Element("ReceiptNumber") ?? string.Empty,
                Amount = (decimal?)element.Element("Amount") ?? 0,
                Date = (DateTime?)element.Element("Date") ?? DateTime.Now,
                FilePath = (string?)element.Element("FilePath") ?? string.Empty
            };
        }

        public new void Update(ReceiptDetails entity)
        {
            throw new LockedReceiptException(entity.ReceiptNumber);
        }

        public new void Delete(int id)
        {
            var receipt = GetById(id);
            throw new LockedReceiptException(receipt?.ReceiptNumber ?? id.ToString());
        }
    }
}

