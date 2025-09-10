using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proje.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace Proje.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {

        private readonly IDailyLogService _dailyLogService;
        private readonly INoteService _noteService;

        public HomeController(IDailyLogService dailyLogService, INoteService noteService)
        {
            _dailyLogService = dailyLogService;
            _noteService = noteService;
        }

        public IActionResult Index()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);        

            if (userIdValue == null)
            {
                return RedirectToAction("Login", "Account"); // Kullanýcý giriþ yapmamýþsa giriþ sayfasýna yönlendir
            }
            var userId = int.Parse(userIdValue);

            var model = new HomeViewModel
            {
                 LogEntry = new DailyLogViewModel
                {
                    Last7DaysLogs = _dailyLogService.GetLast7Days(userId),
                     // Formdaki tarih alanýnýn varsayýlan olarak bugün gelmesi için
                     DateToLog = DateTime.Today
                },
                 NoteEntry = new NoteViewModel
                 {
                     Last7DaysNotes = _noteService.GetLast7Days(userId),
                     NoteDate = DateTime.Today
                 }
            };
            return View(model); 
        }

        [HttpGet]
        public IActionResult EditNote(string date)
        {
            // Session'a düzenlenecek tarihi kaydet
            HttpContext.Session.SetString("EditNoteDate", date);
            return RedirectToAction("Index", "AgizVeDisSagligi");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
