# Mini Shop 🛒

A simple **ASP.NET Core MVC** project that displays a mini online store with product listing, search, category filtering, and product details.

---

## ✨ Features

- Display a list of products
- Search products by name
- Filter products by category
- View product details
- Demo data stored in memory (no database)

---

## 🛠️ Tech Stack

- ASP.NET Core MVC (.NET 10)
- C#
- Razor Views
- Bootstrap 5

---

## 📁 Project Structure

```
Shop/
│
├── Controllers/
│   └── ProductsController.cs
│
├── Models/
│   └── Product.cs
│
├── Views/
│   └── Products/
│       ├── Index.cshtml
│       └── Details.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
└── shop.csproj
```

---

## 🚀 Getting Started

```bash
# 1. Clone the repository
git clone https://github.com/Mahmoudelsharkawy09/Mini-shop.git

# 2. Navigate into the project folder
cd Mini-shop

# 3. Run the project
dotnet run
```

Then open your browser at:
```
https://localhost:5001
```
or the URL shown in the terminal.

---

## 🧩 Data Model

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
}
```

---

## 🧭 Routes

| Route | Description |
|---|---|
| `/Products` | List all products + search + filter |
| `/Products?search=mouse` | Search by name |
| `/Products?category=Electronics` | Filter by category |
| `/Products/Details/{id}` | View a single product's details |

---

## 📌 Notes

- Data is currently **in-memory** (a static list inside the controller) — no database is used.
- Search is case-insensitive.
- This is a learning/demo project, not production-ready.

---

## 👤 Author

**Mahmoud Elsharkawy**
- GitHub: [@Mahmoudelsharkawy09](https://github.com/Mahmoudelsharkawy09)
