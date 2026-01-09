using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Services.Interfaces
{
    public interface IRoomService
    {
        List<Room> GetAll();

        Room? GetById(int id);

        List<Room> SearchByRoomName(string name);
    }
}
