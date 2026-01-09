
using CourseeApp.Controllers;
using Services.Services;
using Services.Services.Interfaces;

IRoomService roomService = new RoomService();
RoomController room = new RoomController(roomService);

//room.ShowAllRooms();
//room.ShowById();
room.SearchByName();