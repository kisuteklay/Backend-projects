using AddisEats.Api.Models;

namespace AddisEats.Api.Services
{
    public class MenuService : IMenuService
    {
        private readonly List<MenuItem> _menu = new()
        {
            new MenuItem { Id = 1, Name = "Doro Wot", Category = "Traditional", PriceEtb = 450 },
            new MenuItem { Id = 2, Name = "Tibs", Category = "Traditional", PriceEtb = 550 },
            new MenuItem { Id = 3, Name = "Cheese Burger", Category = "Fast Food", PriceEtb = 350 },
            new MenuItem { Id = 4, Name = "Pizza", Category = "Fast Food", PriceEtb = 600 }
        };

        private int _nextId = 5;

        public List<MenuItem> GetAll(string? category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return _menu;

            return _menu
                .Where(item => item.Category.Equals(
                    category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public MenuItem? GetById(int id)
        {
            return _menu.FirstOrDefault(item => item.Id == id);
        }

        public MenuItem Add(MenuItem item)
        {
            item.Id = _nextId++;
            _menu.Add(item);
            return item;
        }
    }
}