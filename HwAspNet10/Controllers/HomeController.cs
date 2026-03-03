using HwAspNet10.Constants;
using HwAspNet10.Models;
using HwAspNet10.Repositories;
using HwAspNet10.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HwAspNet10.Controllers
{
    public class HomeController(NewsRepository _newsRepository) : Controller
    {
        public IActionResult Index()
        {
            return View(_newsRepository.GetAll());
        }

        [HttpGet]
        public IActionResult StyleSettings()
        {
            string currentTheme = Request.Cookies[CookieKeys.Theme]; ;
            return View(new StyleSettingsViewModel(currentTheme, ThemeValues.All));
        }

        [HttpPost]
        public IActionResult StyleSettings(string selectedTheme)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                Secure = true,
                HttpOnly = true
            };

            Response.Cookies.Append(CookieKeys.Theme, selectedTheme, options);

            return RedirectToAction(nameof(Index));
        }
    }
}
