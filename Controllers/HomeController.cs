using Microsoft.AspNetCore.Mvc;
using RecipeShareApp.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace RecipeShareApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult MyView()
        {
            // App info & usage guide passed via ViewBag
            ViewBag.AppName = "RecipeShareApp";
            ViewBag.Usage = "Browse recipes, mark favorites, and view chef details. Use the table below to pick a recipe.";
            ViewBag.TimeOfDay = GetTimeOfDay();
            return View();
        }

        private string GetTimeOfDay()
        {
            var hour = System.DateTime.Now.Hour;
            if(hour < 12) return "Morning";
            if(hour < 17) return "Afternoon";
            if(hour < 21) return "Evening";
            return "Night";
        }

        [HttpGet]
        public IActionResult Welcome()
        {
            return View();
        }

        // Demonstration: set a session and cookie for a favorite
        [HttpPost]
        public IActionResult SetFavorite(int recipeId)
        {
            HttpContext.Session.SetInt32("LastRecipeId", recipeId);
            Response.Cookies.Append("favorites", recipeId.ToString(), new CookieOptions { Expires = System.DateTimeOffset.UtcNow.AddDays(30) });
            TempData["Message"] = "Added to favorites!";
            return RedirectToAction("MyView");
        }
    }
}
