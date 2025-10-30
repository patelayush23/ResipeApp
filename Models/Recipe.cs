using System;

namespace RecipeShareApp.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Chef? Chef { get; set; }
        public Cuisine? Cuisine { get; set; }
        // nullable spice level (0 = none, higher = more spicy)
        public int? SpiceLevel { get; set; }
        public int CookingMinutes { get; set; }
        public string Category { get; set; } = string.Empty; // e.g. Breakfast, Lunch, Dinner, Snack
    }
}
