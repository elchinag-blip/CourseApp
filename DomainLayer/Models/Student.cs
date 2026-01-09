using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Models
{
    public class Student : BaseEntity
    {
        public string? FullName { get; set; }

        public int? Age { get; set; }
    }
}
