# 🏪 Product CRUD API

Projekt praktik — **ASP.NET Core 8 Web API** me operacione të plota CRUD për menaxhimin e produkteve të një dyqani.  
Të dhënat ruhen **në memorie** nëpërmjet klasës statike `ProductStore` — nuk kërkohet databazë.

---

## 📁 Struktura e Projektit

```
ProductCRUD/
├── Controllers/
│   └── ProductsController.cs   ← Endpoint-et e API-t (CRUD)
├── Models/
│   └── Product.cs              ← Modeli Product + DTO-të
├── Services/
│   └── ProductService.cs       ← Logjika CRUD + ProductStore (statike)
├── Program.cs                  ← Konfigurimi i aplikacionit
├── appsettings.json
└── ProductCRUD.csproj
```

---

## 🚀 Si ta ekzekutoni

### Kërkesat
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Hapat

```bash
# 1. Klononi repository-n
git clone https://github.com/USERNAME/ProductCRUD.git
cd ProductCRUD

# 2. Ekzekutoni projektin
dotnet run

# 3. Hapni shfletuesin
# Swagger UI: http://localhost:5000
```

---

## 📌 Endpoint-et e API-t

| Metoda   | URL                              | Përshkrimi                          |
|----------|----------------------------------|-------------------------------------|
| `GET`    | `/api/products`                  | Merr të gjithë produktet            |
| `GET`    | `/api/products?search=laptop`    | Kërko sipas emrit / përshkrimit     |
| `GET`    | `/api/products?category=Libra`   | Filtro sipas kategorisë             |
| `GET`    | `/api/products/{id}`             | Merr një produkt sipas ID-së        |
| `POST`   | `/api/products`                  | Krijo një produkt të ri             |
| `PUT`    | `/api/products/{id}`             | Përditëso një produkt ekzistues     |
| `DELETE` | `/api/products/{id}`             | Fshi një produkt                    |

---

## 📝 Shembuj Kërkesash

### ➕ CREATE — Krijo produkt të ri
```http
POST /api/products
Content-Type: application/json

{
  "name":        "Monitor 24 inch",
  "category":    "Elektronikë",
  "price":       220.00,
  "stock":       15,
  "description": "Monitor Full HD, IPS Panel, 75Hz"
}
```
**Përgjigje (201 Created):**
```json
{
  "success": true,
  "message": "Produkti u krijua me sukses.",
  "data": { "id": 6, "name": "Monitor 24 inch", ... }
}
```

---

### 📋 READ — Merr të gjithë produktet
```http
GET /api/products
```
```json
{
  "success": true,
  "count": 5,
  "data": [ { "id": 1, "name": "Laptop Dell", ... }, ... ]
}
```

---

### ✏️ UPDATE — Përditëso produkt
```http
PUT /api/products/1
Content-Type: application/json

{
  "name":     "Laptop Dell XPS",
  "category": "Elektronikë",
  "price":    950.00,
  "stock":    8,
  "description": "Laptop i përditësuar me 32GB RAM"
}
```

---

### 🗑️ DELETE — Fshi produkt
```http
DELETE /api/products/2
```
```json
{
  "success": true,
  "message": "Produkti me ID 2 u fshi me sukses."
}
```

---

## 🔍 Veçoritë Kryesore

- ✅ **CRUD i plotë** — Create, Read, Update, Delete
- ✅ **Kërkim** — `?search=laptop`
- ✅ **Filtrim sipas kategorisë** — `?category=Elektronikë`
- ✅ **Validim** — kontrollon çmimin dhe stokun negativ
- ✅ **Klasë statike** — `ProductStore` pa databazë
- ✅ **Swagger UI** — testim vizual i të gjitha endpoint-eve

---

## 🛠️ Teknologjitë

| Teknologjia         | Versioni |
|---------------------|----------|
| ASP.NET Core        | 8.0      |
| C#                  | 12       |
| Swashbuckle/Swagger | 6.5      |

---

## 👨‍💻 Autori

Projekt praktik akademik — Menaxhim Produktesh me ASP.NET Core Web API.
