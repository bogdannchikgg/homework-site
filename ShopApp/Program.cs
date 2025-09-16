using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Order> Orders { get; set; } = new();
    public List<UserRole> UserRoles { get; set; } = new();
}

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<UserRole> UserRoles { get; set; } = new();
}

public class UserRole
{
    public int UserId { get; set; }
    public User User { get; set; }

    public int RoleId { get; set; }
    public Role Role { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }

    public List<ProductPhoto> Photos { get; set; } = new();
}

public class ProductPhoto
{
    public int Id { get; set; }
    public string Url { get; set; } = "";

    public int ProductId { get; set; }
    public Product Product { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductPhoto> ProductPhotos => Set<ProductPhoto>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=shop.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Products)
            .WithOne(p => p.Category)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Product>()
            .HasMany(p => p.Photos)
            .WithOne(ph => ph.Product)
            .HasForeignKey(ph => ph.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Orders)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);
    }
}

using var db = new AppDbContext();
db.Database.EnsureCreated();

var random = new Random();

if (!db.Users.Any())
{
    for (int i = 1; i <= 5; i++)
        db.Users.Add(new User { Name = $"User{i}" });
    db.SaveChanges();
}

if (!db.Roles.Any())
{
    var roles = new List<Role>
    {
        new Role { Name = "Admin" },
        new Role { Name = "Manager" },
        new Role { Name = "Customer" },
        new Role { Name = "Guest" }
    };
    db.Roles.AddRange(roles);
    db.SaveChanges();
}

if (!db.UserRoles.Any())
{
    var users = db.Users.ToList();
    var roles = db.Roles.ToList();
    foreach (var user in users)
    {
        var countRoles = random.Next(1, 4);
        var selectedRoles = roles.OrderBy(x => random.Next()).Take(countRoles).ToList();
        foreach (var role in selectedRoles)
            db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
    }
    db.SaveChanges();
}

if (!db.Categories.Any())
{
    var categories = new List<Category>
    {
        new Category { Name = "Electronics" },
        new Category { Name = "Books" },
        new Category { Name = "Clothing" }
    };
    db.Categories.AddRange(categories);
    db.SaveChanges();
}

if (!db.Products.Any())
{
    var categories = db.Categories.ToList();
    for (int i = 1; i <= 10; i++)
    {
        var category = categories[random.Next(categories.Count)];
        var product = new Product { Name = $"Product{i}", Price = 10 + i * 5, CategoryId = category.Id };
        db.Products.Add(product);
        db.SaveChanges();

        int photoCount = random.Next(1, 4);
        for (int j = 1; j <= photoCount; j++)
            db.ProductPhotos.Add(new ProductPhoto { ProductId = product.Id, Url = $"https://example.com/product{i}_photo{j}.jpg" });
        db.SaveChanges();
    }
}

if (!db.Orders.Any())
{
    var users = db.Users.ToList();
    var products = db.Products.ToList();

    for (int i = 1; i <= 10; i++)
    {
        var user = users[random.Next(users.Count)];
        var order = new Order { UserId = user.Id };

        int itemsCount = random.Next(2, 5);
        var chosenProducts = products.OrderBy(x => random.Next()).Take(itemsCount).ToList();

        foreach (var p in chosenProducts)
            order.Items.Add(new OrderItem { ProductId = p.Id, Quantity = random.Next(1, 4) });

        db.Orders.Add(order);
    }
    db.SaveChanges();
}

bool exit = false;
while (!exit)
{
    Console.WriteLine("\n=== MENU ===");
    Console.WriteLine("1. Show Users");
    Console.WriteLine("2. Show Products");
    Console.WriteLine("3. Show Orders");
    Console.WriteLine("4. Exit");
    Console.WriteLine("5. Show full info for a User");
    Console.Write("Choice: ");

    switch (Console.ReadLine())
    {
        case "1":
            foreach (var u in db.Users.Include(u => u.Orders)
                                      .Include(u => u.UserRoles).ThenInclude(ur => ur.Role))
            {
                var roleNames = string.Join(", ", u.UserRoles.Select(ur => ur.Role.Name));
                Console.WriteLine($"{u.Id}. {u.Name} (Orders: {u.Orders.Count}, Roles: {roleNames})");
            }
            break;

        case "2":
            foreach (var p in db.Products.Include(p => p.Category).Include(p => p.Photos))
            {
                var photoUrls = string.Join(", ", p.Photos.Select(ph => ph.Url));
                Console.WriteLine($"{p.Id}. {p.Name} - ${p.Price} - Category: {p.Category.Name} - Photos: {photoUrls}");
            }
            break;

        case "3":
            var orders = db.Orders.Include(o => o.User)
                                  .Include(o => o.Items).ThenInclude(oi => oi.Product)
                                  .ToList();
            foreach (var o in orders)
            {
                Console.WriteLine($"\nOrder {o.Id} by {o.User.Name}:");
                foreach (var item in o.Items)
                    Console.WriteLine($"  - {item.Product.Name} x{item.Quantity} (${item.Product.Price * item.Quantity})");
            }
            break;

        case "5":
            Console.Write("Enter User ID: ");
            if (!int.TryParse(Console.ReadLine(), out var userId))
            {
                Console.WriteLine("Invalid number");
                break;
            }

            var user = db.Users.Include(u => u.Orders)
                               .ThenInclude(o => o.Items)
                               .ThenInclude(oi => oi.Product)
                               .Include(u => u.UserRoles)
                               .ThenInclude(ur => ur.Role)
                               .FirstOrDefault(u => u.Id == userId);

            if (user == null)
            {
                Console.WriteLine("User not found");
                break;
            }

            var rolesList = string.Join(", ", user.UserRoles.Select(ur => ur.Role.Name));
            Console.WriteLine($"\nUser: {user.Name} (ID: {user.Id}) - Roles: {rolesList}");
            if (user.Orders.Count == 0)
            {
                Console.WriteLine("No orders for this user.");
                break;
            }

            foreach (var order in user.Orders)
            {
                Console.WriteLine($"\nOrder {order.Id}:");
                foreach (var item in order.Items)
                    Console.WriteLine($"  - {item.Product.Name} x{item.Quantity} (${item.Product.Price} each, Total: ${item.Product.Price * item.Quantity})");
            }
            break;

        case "4": exit = true; break;

        default: Console.WriteLine("Invalid"); break;
    }
}
