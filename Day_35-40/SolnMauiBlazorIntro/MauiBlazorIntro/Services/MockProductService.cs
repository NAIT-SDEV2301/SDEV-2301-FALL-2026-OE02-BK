using MauiBlazorIntro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{

    public class MockProductService : IProductService
    {
        private readonly List<Product> _products =
        [
            new Product
        {
            Id = 1,
            Name = "Wireless Mouse",
            Category = "Accessories",
            Price = 24.99m,
            Description = "Comfortable wireless mouse."
        },
        new Product
        {
            Id = 2,
            Name = "Mechanical Keyboard",
            Category = "Accessories",
            Price = 89.99m,
            Description = "Mechanical keyboard with backlight."
        },
        new Product
        {
            Id = 3,
            Name = "27-inch Monitor",
            Category = "Displays",
            Price = 279.00m,
            Description = "QHD display with thin bezels."
        },
        new Product
        {
            Id = 4,
            Name = "USB-C Hub",
            Category = "Accessories",
            Price = 49.99m,
            Description = "USB-C hub with multiple ports."
        }
        ];

        public IReadOnlyList<Product> GetProducts()
        {
            return _products;
        }

        public Product? GetProductById(int id)
        {
            return _products
                .FirstOrDefault(product => product.Id == id);
        }
    }
}
