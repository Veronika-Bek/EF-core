using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MatchShop;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Магазин спичек «Чирк»: проект запущен!");

using var db = new ShopContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

// Шаг 3: Заполнение базы данными
Console.WriteLine("\n=== Шаг 3: Заполнение ===");

var ivan = new Customer { Name = "Иван Петров", Phone = "+7 900 111-22-33", City = "Омск" };
var olga = new Customer { Name = "Ольга Смирнова", Phone = "+7 900 444-55-66", City = "Томск" };
var anna = new Customer { Name = "Анна Иванова", Phone = "+7 900 777-88-99", City = "Омск" };
var boris = new Customer { Name = "Борис Сидоров", Phone = "+7 900 000-11-22", City = "Новосибирск" };

db.Customers.AddRange(ivan, olga, anna, boris);

var matches1 = new Product { Name = "Обычные", Price = 50m, MatchesCount = 50, Stock = 100 };
var matches2 = new Product { Name = "Каминные", Price = 150m, MatchesCount = 40, Stock = 20, Description = "Горят даже под дождем" };
var matches3 = new Product { Name = "Хозяйственные", Price = 80m, MatchesCount = 100, Stock = 50 };
var matches4 = new Product { Name = "Декоративные", Price = 300m, MatchesCount = 10, Stock = 5, Description = "Пахнут лавандой" };
var matches5 = new Product { Name = "Туристические", Price = 120m, MatchesCount = 30, Stock = 0 };

db.Products.AddRange(matches1, matches2, matches3, matches4, matches5);

var order1 = new Order { Customer = ivan, Product = matches2, Quantity = 3, OrderDate = DateTime.UtcNow };
var order2 = new Order { Customer = ivan, Product = matches1, Quantity = 10, OrderDate = DateTime.UtcNow };
var order3 = new Order { Customer = olga, Product = matches3, Quantity = 5, OrderDate = DateTime.UtcNow };
var order4 = new Order { Customer = anna, Product = matches4, Quantity = 1, OrderDate = DateTime.UtcNow };

db.Orders.AddRange(order1, order2, order3, order4);
db.SaveChanges();

// Шаг 4: Выборка данных
Console.WriteLine("\n=== Шаг 4: Выборка ===");

Console.WriteLine("\nСпички дешевле 100 руб:");
var cheapMatches = db.Products.Where(p => p.Price < 100).OrderBy(p => p.Price).ToList();
foreach (var p in cheapMatches) Console.WriteLine($"{p.Name} - {p.Price} руб.");

int inStockCount = db.Products.Count(p => p.Stock > 0);
Console.WriteLine($"\nВидов спичек в наличии: {inStockCount}");

Console.WriteLine("\nТоп-3 самых дорогих:");
var top3 = db.Products.OrderByDescending(p => p.Price).Take(3).ToList();
foreach (var p in top3) Console.WriteLine($"{p.Name} - {p.Price} руб.");

Console.WriteLine("\nВсе заказы:");
var allOrders = db.Orders.Include(o => o.Customer).Include(o => o.Product).ToList();
decimal totalRevenue = 0;
foreach (var o in allOrders)
{
    decimal orderSum = o.Product.Price * o.Quantity;
    totalRevenue += orderSum;
    Console.WriteLine($"{o.Customer.Name} — {o.Product.Name} — {o.Quantity} шт. — {orderSum} ₽");
}
Console.WriteLine($"Общая выручка: {totalRevenue} ₽");

// Шаг 5: Изменение данных

Console.WriteLine("\n=== Шаг 5: Изменение ===");

var ivanDb = db.Customers.First(c => c.Name == "Иван Петров");
ivanDb.Phone = "+7 900 999-00-00";
Console.WriteLine("Телефон Ивана изменен.");

foreach (var p in db.Products)
{
    p.Price = p.Price * 1.1m; 
}

var outOfStock = db.Products.First(p => p.Name == "Туристические");
outOfStock.Stock = 0;
Console.WriteLine("Цены подняты на 10%, остаток 'Туристических' обнулен.");

db.SaveChanges(); 

Console.WriteLine("\nПопытка оформить заказ на 2 коробки 'Декоративных'...");
var productForOrder = db.Products.First(p => p.Name == "Декоративные");
if (productForOrder.Stock >= 2)
{
    db.Orders.Add(new Order { Customer = ivanDb, Product = productForOrder, Quantity = 2, OrderDate = DateTime.UtcNow });
    productForOrder.Stock -= 2;
    db.SaveChanges(); 
    Console.WriteLine("Заказ оформлен, остаток списан.");
}
else
{
    Console.WriteLine("Недостаточно на складе");
}

// Шаг 6: Удаление данных

Console.WriteLine("\n=== Шаг 6: Удаление ===");

var olgaDb = db.Customers.First(c => c.Name == "Ольга Смирнова");
db.Customers.Remove(olgaDb);
Console.WriteLine("Ольга удалена.");

var emptyProducts = db.Products.Where(p => p.Stock == 0).ToList();
db.Products.RemoveRange(emptyProducts);
Console.WriteLine($"Удалено товаров без остатка: {emptyProducts.Count}");

db.SaveChanges();

Console.WriteLine("\nПопытка удалить Ивана (у него есть заказы)...");
var ivanWithOrders = db.Customers.First(c => c.Name == "Иван Петров");
db.Customers.Remove(ivanWithOrders);
db.SaveChanges(); 

Console.WriteLine("\nВсе шаги выполнены!");