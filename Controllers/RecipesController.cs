using Microsoft.AspNetCore.Mvc;
using RecipeShareApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using RecipeShareApp.Extensions;
using Microsoft.AspNetCore.Http;

namespace RecipeShareApp.Controllers
{
    public class RecipesController : Controller
    {
        private readonly System.Net.Http.IHttpClientFactory _httpClientFactory;

        public RecipesController(System.Net.Http.IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // Index shows a bootstrap table of recipes; supports query string ?category=Breakfast

        public IActionResult Index(string? category)
        {
            // Use query string
            var cat = category ?? Request.Query["category"].ToString() ?? "All";

            var recipes = GetSampleRecipes();
            if(!string.IsNullOrEmpty(category))
                recipes = recipes.FindAll(r => r.Category == category);

            ViewBag.Category = cat;
            return View(recipes);
        }

        // Async method to fetch a recipe from a (fake/sample) remote API
        public async Task<IActionResult> FetchFromApi(int id)
        {
            var client = _httpClientFactory.CreateClient();
            // Note: Replace with a real API endpoint if available.
            var url = $"https://api.sampleapis.com/recipes/recipes/{id}";
            try
            {
                var resp = await client.GetAsync(url);
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync();
                // simply return raw json in this demo
                return Content(json, "application/json");
            }
            catch
            {
                return Json(new { error = "Could not fetch remote recipe. (This demo uses a placeholder URL.)" });
            }
        }

        // Hidden field demo: verify token posted from form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyAndView(int id, string verificationToken)
        {
            // Hidden field verification token would be validated here; demo accepts any token
            ViewBag.Token = verificationToken;
            var recipe = GetSampleRecipes().Find(r => r.Id == id);
            return View("Details", recipe);
        }

        public IActionResult Details(int id)
        {
            var recipe = GetSampleRecipes().Find(r => r.Id == id);
            return View(recipe);
        }

        private List<Recipe> GetSampleRecipes()
        {
            var chef = new Chef { Id = 1, Name = "Aarti Sharma", Bio = "Home chef and food blogger."};
            var cuisine = new Cuisine { Id = 1, Name = "Indian", Region = "South Asia" };
            var list = new List<Recipe>();
            for(int i=1;i<=10;i++)
            {
                list.Add(new Recipe {
                    Id = i,
                    Title = $"Recipe {i}",
                    Description = $"A delicious sample recipe #{i}.",
                    Chef = chef,
                    Cuisine = cuisine,
                    SpiceLevel = (i % 3 == 0) ? (int?)null : i % 5,
                    CookingMinutes = 10 + i * 5,
                    Category = (i % 4 == 1) ? "Breakfast" : (i % 4 == 2) ? "Lunch" : (i % 4 == 3) ? "Dinner" : "Snack"
                });
            }
            return list;
        }
    }
}
