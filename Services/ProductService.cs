using ProductCRUD.Models;

namespace ProductCRUD.Services
{
    // ============================================================
    //  Klasa statike — ruan të dhënat në memorie (pa databazë)
    // ============================================================
    public static class ProductStore
    {
        private static int _nextId = 6;

        public static List<Product> Products { get; } = new()
        {
            new Product { Id = 1, Name = "Laptop Dell",       Category = "Elektronikë",  Price = 850.00, Stock = 10, Description = "Laptop 15 inch, 16GB RAM, 512GB SSD" },
            new Product { Id = 2, Name = "Karrige Zyre",      Category = "Mobilje",      Price = 120.00, Stock = 25, Description = "Karrige ergonomike me mbështetëse shpine" },
            new Product { Id = 3, Name = "Tastierë Wireless", Category = "Elektronikë",  Price = 45.00,  Stock = 50, Description = "Tastierë Bluetooth, bateri 12 muaj" },
            new Product { Id = 4, Name = "Çaj Mali",          Category = "Ushqimore",    Price = 3.50,   Stock = 200, Description = "Çaj natyral i malit shqiptar, 100g" },
            new Product { Id = 5, Name = "Libër Algoritme",   Category = "Libra",        Price = 18.00,  Stock = 30, Description = "Hyrje në Algoritme dhe Struktura të Dhënash" },
        };

        public static int NextId() => _nextId++;
    }

    // ============================================================
    //  Shërbimi — gjithë logjika CRUD
    // ============================================================
    public class ProductService
    {
        // READ — të gjithë produktet
        public List<Product> GetAll() => ProductStore.Products;

        // READ — një produkt
        public Product? GetById(int id) =>
            ProductStore.Products.FirstOrDefault(p => p.Id == id);

        // READ — kërko sipas emrit ose kategorisë
        public List<Product> Search(string query)
        {
            var q = query.ToLower();
            return ProductStore.Products
                .Where(p => p.Name.ToLower().Contains(q)
                         || p.Category.ToLower().Contains(q)
                         || p.Description.ToLower().Contains(q))
                .ToList();
        }

        // READ — filtro sipas kategorisë
        public List<Product> GetByCategory(string category) =>
            ProductStore.Products
                .Where(p => p.Category.ToLower() == category.ToLower())
                .ToList();

        // CREATE
        public Product Create(CreateProductDto dto)
        {
            var product = new Product
            {
                Id          = ProductStore.NextId(),
                Name        = dto.Name,
                Category    = dto.Category,
                Price       = dto.Price,
                Stock       = dto.Stock,
                Description = dto.Description,
                CreatedAt   = DateTime.UtcNow
            };
            ProductStore.Products.Add(product);
            return product;
        }

        // UPDATE
        public Product? Update(int id, UpdateProductDto dto)
        {
            var product = GetById(id);
            if (product is null) return null;

            product.Name        = dto.Name;
            product.Category    = dto.Category;
            product.Price       = dto.Price;
            product.Stock       = dto.Stock;
            product.Description = dto.Description;
            return product;
        }

        // DELETE
        public bool Delete(int id)
        {
            var product = GetById(id);
            if (product is null) return false;
            ProductStore.Products.Remove(product);
            return true;
        }
    }
}
