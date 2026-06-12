using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public abstract class Person : IEntity
    {
        [SetsRequiredMembers]
        protected Person() { Name = string.Empty; Email = string.Empty; }

        [XmlAttribute]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
    }
}
