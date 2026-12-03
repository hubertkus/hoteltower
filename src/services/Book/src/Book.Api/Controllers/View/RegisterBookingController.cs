using Booking.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using User.RegisterUser.Dtos;
using Room.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Register.Controllers;

public class RegisterBookingController : Controller
{
    private readonly HttpClient httpClient;
    private readonly IRoomRepository roomRepository;
    public RegisterBookingController(IHttpClientFactory httpClientFactory, IRoomRepository roomRepositoryFactory)
    {
        httpClient = httpClientFactory.CreateClient("Booking");
        roomRepository = roomRepositoryFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index(RegisterUserResponse model)
    {
        var rooms = roomRepository.GetRooms();
        var roomItems = new List<SelectListItem>();
        foreach (var room in rooms)
        {
            roomItems.Add(new SelectListItem
            {
                Value = (await roomRepository.GetRoomIdByName(room.Name)).ToString(),
                Text = room.Name
            });
        }

        return View(new RegisterBookingViewModel
        {
            UserId = model.Id,
            Rooms = roomItems
        });
    }

    [HttpPost]
    public async Task<IActionResult> Index(RegisterBookingViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await httpClient.PostAsJsonAsync("register/booking", model);

        if (!response.IsSuccessStatusCode)
            return View(model);

        return Content("<h2 style='color: green;'>Pokój zarejestrowano pomyślnie</h2>","text/html; charset=utf-8");
    }
}