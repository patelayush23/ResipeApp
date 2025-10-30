using System;

namespace RecipeShareApp.Extensions
{
    public static class CookingTimeExtensions
    {
        // Return human-friendly cooking time like "1 hr 20 min"
        public static string ToFriendlyTime(this int minutes)
        {
            if (minutes < 60) return $"{minutes} min";
            var hrs = minutes / 60;
            var mins = minutes % 60;
            return mins == 0 ? $"{hrs} hr" : $"{hrs} hr {mins} min";
        }
    }
}
