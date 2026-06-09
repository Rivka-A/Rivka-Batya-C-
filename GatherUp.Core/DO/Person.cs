using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{

    public abstract class Person: IEntity
    {
        public required int Id { get; set; }
        public required string Name { get; init; }
        public required string Email { get; init; }
    }
}

