using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Protocols.Configuration;
using Proje.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace Proje.Controllers
{
    [Authorize]
    public class AgizVeDisSagligiController : Controller
    {
        private readonly IDailyLogService _dailyLogService;
        private readonly IGoalService _goalService;
        private readonly INoteService _noteService;

        public AgizVeDisSagligiController(IDailyLogService dailyLogService, IGoalService goalService, INoteService noteService)
        {
            _dailyLogService = dailyLogService;
            _goalService = goalService;
            _noteService = noteService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdValue == null)
            {
                return RedirectToAction("Login", "Account"); // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendir
            }
            var userId = int.Parse(userIdValue);

            var model = new AgizVeDisSagligiViewModel
            {
                ExistingGoals = _goalService.GetGoalsByUserId(userId),
                LogEntry = new DailyLogViewModel
                {
                    Last7DaysLogs = _dailyLogService.GetLast7Days(userId),
                    // Formdaki tarih alanının varsayılan olarak bugün gelmesi için
                    DateToLog = DateTime.Today
                },
                NoteEntry = new NoteViewModel
                {
                    Last7DaysNotes = _noteService.GetLast7Days(userId),
                    NoteDate = DateTime.Today
                },
                
            };

            // Eğer Session'da "EditNoteDate" varsa, bunu NoteDate olarak ayarla
            var editDateStr = HttpContext.Session.GetString("EditNoteDate");
            if (!string.IsNullOrEmpty(editDateStr))
            {
                if (DateTime.TryParse(editDateStr, out DateTime editDate))
                {
                    model.NoteEntry.NoteDate = editDate;
                }
                HttpContext.Session.Remove("EditNoteDate"); // Session'ı temizle
            }

            return View(model);
        }


        [HttpGet]
        public JsonResult GetLogForDate(DateTime date)
        {
            try
            {
                var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdValue == null)
                {
                    return Json(new { success = false, message = "Kullanıcı giriş yapmamış." });
                }
                var userId = int.Parse(userIdValue);

                var log = _dailyLogService.GetByDate(userId, date);

                if (log == null)
                {
                    return Json(new { success = false, message = "Belirtilen tarihe ait kayıt bulunamadı." });
                }

                return Json(new
                {
                    success = true,
                    found = true,
                    brushed = log.Brushed,
                    flossed = log.Flossed,
                    rinsed = log.Rinsed
                });
            }

            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }


        //Hedef Ekleme Formu
        [HttpPost]
        public IActionResult AddGoal(AgizVeDisSagligiViewModel model)
        {


            // Sadece NewGoal ile ilgili validasyonları kontrol et
            if (ModelState.GetFieldValidationState("NewGoal.Title") == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid &&
                ModelState.GetFieldValidationState("NewGoal.Period") == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid &&
                ModelState.GetFieldValidationState("NewGoal.Importance") == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid)
            {
                var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdValue == null)
                {
                    return RedirectToAction("Login", "Account"); // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendir
                }
                var userId = int.Parse(userIdValue);

                var newGoalEntity = new Goal
                {
                    UserId = userId,
                    Title = model.NewGoal.Title,
                    Description = model.NewGoal.Description ?? string.Empty,
                    Period = model.NewGoal.Period,
                    Importance = model.NewGoal.Importance,
                    IsActive = true
                };

                try
                {
                    _goalService.Add(newGoalEntity);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return Json(new { success = false, message = string.Join("\n", errors) });

        }

        //Aktivite Ekleme Formu
        [HttpPost]
        public IActionResult SaveLog(AgizVeDisSagligiViewModel model)
        {


            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userIdValue == null)
            {

                return RedirectToAction("Login", "Account"); // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendir
            }


            var userId = int.Parse(userIdValue);


            if (ModelState.GetFieldValidationState("LogEntry.DateToLog") == Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid)
            {
                var log = new DailyLog
                {
                    UserId = userId,
                    LogDate = model.LogEntry.DateToLog,
                    Brushed = model.LogEntry.Brushed,
                    Flossed = model.LogEntry.Flossed,
                    Rinsed = model.LogEntry.Rinsed
                };



                _dailyLogService.AddOrUpdate(log);



                // İşlemden sonra, sayfanın güncel halini göstermek için Index'e yönlendir.
                return RedirectToAction("Index");
            }


            model.LogEntry.Last7DaysLogs = _dailyLogService.GetLast7Days(userId);
            model.ExistingGoals = _goalService.GetGoalsByUserId(userId);
            return View("Index", model);
        }

        [HttpPost]
        public JsonResult DeleteGoal(int id)
        {

            try
            {
                var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userIdValue == null)
                {
                    return Json(new { success = false, message = "Kullanıcı giriş yapmamış." });
                }

                var userId = int.Parse(userIdValue);

                _goalService.Delete(id, userId);

                return Json(new { success = true, message = "Hedef başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Hedef silinirken bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult SaveNote(AgizVeDisSagligiViewModel model)
        {

            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdValue == null)
            {
                

                return RedirectToAction("Login", "Account"); // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendir
            }
            var userId = int.Parse(userIdValue);

           
            var note = new Note
            {
                UserId = userId,
                NoteText = model.NoteEntry.NoteText ?? string.Empty,
                CreatedDate = model.NoteEntry.NoteDate //NotDate kısmına dikkat et kafa karışmasın
            };

            try
            {
                _noteService.AddOrUpdate(note);              

                return Json(new { success = true });
            }
            catch (Exception ex)
            {          

                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetNoteForDate(DateTime date)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdValue == null)
            {
                return Json(new { success = false, message = "Kullanıcı giriş yapmamış." });
            }

            var userId = int.Parse(userIdValue);
            var note = _noteService.GetByDate(userId, date);

            return Json(new
            {
                success = true,
                found = note != null,
                content = note?.NoteText ?? ""
            });
        }

    }

}
