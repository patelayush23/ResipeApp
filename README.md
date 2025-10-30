# RecipeShareApp

Demo ASP.NET Core MVC application (minimal) with features requested:
- Models: Recipe, Chef, Cuisine (nullable SpiceLevel)
- Extension method for cooking time
- Async method to fetch remote recipe (placeholder URL)
- Session, Cookies, Query String, Hidden Field (anti-forgery)
- Views: MyView (app info + greeting with meal-time image), Welcome, Recipes list (Bootstrap table of 10)
- Custom ports set in Properties/launchSettings.json (http://localhost:5005, https://localhost:5006)

## Run locally

1. Make sure .NET 8 SDK (or compatible .NET SDK) is installed.
2. Open terminal inside this folder:
```bash
cd /path/to/RecipeShareApp
dotnet restore
dotnet run
```
3. Or use VS Code:
- Open folder in VS Code (`code .`)
- Press F5 or use Terminal > Run Task > dotnet run

The default URL from launchSettings will show in console (http://localhost:5005).

## Notes
- The async API fetch uses a placeholder URL; replace with a real API endpoint if available.
- Images are simple SVG placeholders in wwwroot/images.
