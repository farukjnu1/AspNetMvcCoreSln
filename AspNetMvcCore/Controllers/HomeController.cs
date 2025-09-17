using AspNetMvcCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetMvcCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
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

        public IActionResult BookByMonth()
        {
            return View();
        }

        public IActionResult CheckRoom([FromBody]VmRoomSearch model)
        {
            // sample data
            var today = DateTime.Now;
            var listBooking = new List<VmBooking>();
            var oBooking = new VmBooking();
            oBooking.BookDate = today;
            oBooking.CustomerId = 1;
            oBooking.DailyPrice = 1200;
            oBooking.FromDate = today.AddDays(1);
            oBooking.RoomNum = 205;
            oBooking.ToDate = oBooking.FromDate.AddDays(3);
            oBooking.TotalPrice = (oBooking.ToDate.Date.Subtract(oBooking.FromDate.Date).Days + 1) * oBooking.DailyPrice;
            listBooking.Add(oBooking);
            //
            var listBook = new List<VmBookMonth>();
            var DaysInMonth = DateTime.DaysInMonth(model.Year, model.Month);
            for (var i = 0; i < DaysInMonth; i++)
            {
                var oBook = new VmBookMonth();
                oBook.RoomNum = model.RoomNum;
                oBook.Year = model.Year;
                oBook.Month = model.Month;
                oBook.BookDate = new DateTime(model.Year, model.Month, i + 1);
                oBook.WeekDay = oBook.BookDate.DayOfWeek.ToString();
                var oBooked = (from x in listBooking 
                               where x.RoomNum == model.RoomNum && x.FromDate.Date <= oBook.BookDate.Date && x.ToDate.Date >= oBook.BookDate.Date
                               select x).FirstOrDefault();
                oBook.BookStatus = oBooked == null ? "" : "Booked";
                listBook.Add(oBook);
            }
            return Json(listBook);
        }

    }
}
