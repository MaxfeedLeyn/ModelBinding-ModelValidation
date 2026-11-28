using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ProductsValidation.Models;
using ProductsValidation.Services;

namespace ProductsValidation.Controllers
{
    public class UsersController : Controller
    {
        private readonly List<User> users;

        public UsersController(Data data)
        {
            users = data.Users;
        }

        public IActionResult Index()
        {
            return View("Index", users);
        }

        public IActionResult View(int id)
        {
            User user = users.Find(u => u.Id == id);
            if (user == null)
            {
                return RedirectToAction("Index");
            }

            return View(user);
        }

        // Usage: /Users/Create?name=John&email=john@example.com&role=user
        [HttpGet]
        public IActionResult Create([FromQuery] User user)
        {
            ModelState.Clear();
            return View(user);
        }

        // Values are taken from the query string only (the form posts to a URL carrying them).
        [HttpPost, ActionName("Create")]
        public IActionResult CreatePost([FromQuery] User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            user.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
            users.Add(user);
            return RedirectToAction("View", new { id = user.Id });
        }
    }
}
