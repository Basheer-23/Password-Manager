using Microsoft.AspNetCore.Mvc;
using SecurePass_AI.Services;
using SecurePass_AI.Models;
using System.Linq;

namespace SecurePass_AI.Controllers
{
    public class HomeController : Controller
    {
        private readonly PasswordService _passwordService;

        public HomeController(PasswordService passwordService)
        {
            _passwordService = passwordService;
        }

        // الصفحة الرئيسية
        public IActionResult Welcome() => View();

        // Analyzer (GET)
        public IActionResult Analyzer() => View();

        // Analyzer (POST)
        [HttpPost]
        public IActionResult Analyzer(string password)
        {
            if (!string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Result = _passwordService.AnalyzePassword(password);
                _passwordService.SavePassword(password);
            }
            return View();
        }

        // Generator (GET)
        public IActionResult Generator() => View();

        // Generator (POST)
        [HttpPost]
        public IActionResult Generator(int length = 12)
        {
            var password = _passwordService.GeneratePassword(length);
            ViewBag.Password = password;
            ViewBag.Breached = _passwordService.IsBreached(password);

            _passwordService.SavePassword(password);

            return View();
        }

        // Breach (GET)
        public IActionResult Breach() => View();

        // Breach (POST)
        [HttpPost]
        public IActionResult Breach(string password)
        {
            if (!string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Password = password;
                ViewBag.Breached = _passwordService.IsBreached(password);
                _passwordService.SavePassword(password);
            }
            return View();
        }

        // Passwords Dashboard + Search
        public IActionResult Passwords(string search)
        {
            var data = _passwordService.GetAllPasswords();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(p =>
                    p.Strength.Contains(search) ||
                    p.PasswordHash.Contains(search)
                ).ToList();
            }

            return View(data);
        }

        // Delete Password
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _passwordService.Delete(id);
            return RedirectToAction("Passwords");
        }
    }
}