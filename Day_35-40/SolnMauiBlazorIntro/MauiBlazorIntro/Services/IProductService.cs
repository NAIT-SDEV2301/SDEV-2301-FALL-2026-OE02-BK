using MauiBlazorIntro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiBlazorIntro.Services
{
    public interface IProductService
    {
        IReadOnlyList<Product> GetProducts();

        Product? GetProductById(int id);
    }
}
