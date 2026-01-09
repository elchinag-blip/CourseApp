using DomainLayer.Models;
using Services.Services;
using Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseeApp.Controllers
{
    public class RoomController
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        private void ShowItem(List<Room> rooms)
        {
            foreach (var item in rooms)
            {
                string data = $"Id: {item.Id}, Name: {item.Name}, Capacity: {item.Capacity}";
                Console.WriteLine(data);
            }
        }

        public void ShowAllRooms()
        {
            var rooms = _roomService.GetAll();
            ShowItem(rooms);
        }

        public void ShowById()
        {
            while (true)
            {
                Console.WriteLine("enter id");
                string idInput = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(idInput))
                {
                    Console.WriteLine("can't be null");
                    continue;
                }

                if (!int.TryParse(idInput, out int id))
                {
                    Console.WriteLine("must be number");
                    continue;
                }

                var resId = _roomService.GetById(id);
                if (resId == null)
                {
                    Console.WriteLine("data not found");
                    continue;
                }

                ShowItem(new List<Room> { resId });
                return;
            }
        }

        public void SearchByName()
        {
            while (true)
            {
                Console.WriteLine("enter room name");
                string? name = Console.ReadLine();

                var resName = _roomService.SearchByRoomName(name);

                if (resName.Count == 0)
                {
                    Console.WriteLine("data not found");
                    continue;
                }

                var resNames = _roomService.SearchByRoomName(name);
                ShowItem(resName);
                return;
            }
        }
    }
}
