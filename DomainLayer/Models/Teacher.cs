using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Models
{
    public class Teacher : BaseEntity
    {
        public string? FullName { get; set; }
        public int Age { get; set; }
    }
}
