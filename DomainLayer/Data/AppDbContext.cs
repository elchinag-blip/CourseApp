using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DomainLayer.Data
{
    public class AppDbContext
    {
        public List <Room> GetAllRoom()
        {
            var rooms = new List<Room>
            {
                new Room {Id = 1, Name = "PA101", Capacity = "10 student" },
                new Room {Id = 2, Name = "PA102", Capacity = "12 student"},
                new Room {Id = 3, Name = "PA103", Capacity = "15 student"},
                new Room{Id = 4, Name = "PA104", Capacity = "11 student"}
            };
            return rooms;
        }

        public List<Student> GetAllStudent()
        {
            var studens = new List<Student>
            {
                new Student {Id = 1, FullName = "Zamin Memmedov", Age = 18},
                new Student {Id = 2, FullName = "Flora Agayeva", Age = 42},
                new Student {Id = 3, FullName = "Eli Salahov", Age = 17},
                new Student {Id = 4, FullName = "Yusif Melikov", Age = 25},
                new Student {Id = 5, FullName = "Ugur Sultanov", Age = 22}
            };
            return studens;
        }

        public List<Teacher> GetAllteacher()
        {
            var teachers = new List<Teacher>
            {
                new Teacher{Id = 1, FullName = "Leyla Memmedova", Age = 25},
                new Teacher {Id = 2, FullName = "Sara Soltanova", Age = 28},
                new Teacher {Id = 3, FullName = "Serdar Quliyev", Age = 30},
                new Teacher {Id = 4, FullName = "Namiq Qurbanov", Age = 35}
            };
            return teachers;
        }
    }
}
