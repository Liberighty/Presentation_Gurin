using DynamicLinqDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace DynamicLinqDemo.Controllers;

public sealed class CatalogController : Controller
{
    private static readonly Product[] Catalog =
    [
        new("Клавиатура", "Периферия", 2600, true),
        new("Мышь", "Периферия", 1200, true),
        new("Веб-камера", "Периферия", 3400, false),
        new("Наушники", "Аудио", 2400, true),
        new("Колонки", "Аудио", 1900, false),
        new("Микрофон", "Аудио", 3100, true),
        new("Кабель USB-C", "Аксессуары", 500, true),
        new("Подставка для ноутбука", "Аксессуары", 1500, true),
    ];

    private static readonly string[] Categories = Catalog
        .Select(p => p.Category).Distinct().OrderBy(category => category).ToArray(); //Select выберет все категорории товаров из всех товаров, Distinct уберет повторы 

    [HttpGet]
    public IActionResult Index([FromQuery] CatalogFilter filter)
    {
        if (!ModelState.IsValid || filter.MaxPrice < 0 ||
            (filter.Category is { Length: > 0 } category && !Categories.Contains(category)))        //Contains проверяет, есть ли такая категория в массиве Categories. Если её нет, то 1. Левая часть проверяет наличие текста в поиске по категориям
        {
            return View(new CatalogPage(filter, [], Categories, [],
                "Укажите допустимую категорию и целую неотрицательную цену."));
        }

        IQueryable<Product> query = Catalog.AsQueryable();
        var steps = new List<string> { "Catalog.AsQueryable()" };  //пока пустой список, в него изначально попадут вообще все товары, пока фильтры неактивны

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();                  //Trim убирает " пробелы " по краям текста
            query = query.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));   //Where ищет то, где имя соотвествует полученному из поиска   
            steps.Add("Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))");
        }

        if (!string.IsNullOrEmpty(filter.Category))
        {
            var selectedCategory = filter.Category;
            query = query.Where(p => p.Category == selectedCategory);
            steps.Add("Where(p => p.Category == selectedCategory)");
        }

        if (filter.MaxPrice is int maxPrice)
        {
            query = query.Where(p => p.Price <= maxPrice);
            steps.Add("Where(p => p.Price <= maxPrice)");
        }

        if (filter.OnlyInStock)
        {
            query = query.Where(p => p.InStock);
            steps.Add("Where(p => p.InStock)");
        }

        var products = query.ToList();
        steps.Add("ToList()");
        return View(new CatalogPage(filter, products, Categories, steps, null));
    }
}
