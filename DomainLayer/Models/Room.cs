using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Models
{
    public class Room : BaseEntity
    {
        public string? Name { get; set; }

        public string? Capacity { get; set; }
    }
}
