using DomainLayer.Data;
using DomainLayer.Models;
using Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;

        public RoomService()
        {
            _context = new AppDbContext();
        }

        public List<Room> GetAll()
        {
            return _context.GetAllRoom();
        }

        public Room? GetById(int id)
        {
            var rooms = _context.GetAllRoom();

            return rooms.FirstOrDefault(n => n.Id == id);
        }

        public List<Room> SearchByRoomName(string name)
        {
            var rooms = _context.GetAllRoom();

            if (!string.IsNullOrWhiteSpace(name))
            {
    
                return rooms;
            }

            return rooms.Where(n => n.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
