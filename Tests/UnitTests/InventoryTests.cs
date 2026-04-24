using NUnit.Framework;
using Core;
using System;

namespace Tests.UnitTests;

public class InventoryTests
{
    [Test]
    public void AddProduct_WhenProductIsNull_ShouldThrowException()
    {
        var cart = new Cart();
        // Null ürün eklendiğinde patlayacak (White Box Test - Fail bekliyoruz)
        Assert.Throws<NullReferenceException>(() => cart.AddProduct(null));
    }

    [Test]
    public void AddProduct_WithValidProduct_ShouldIncreaseProductCount()
    {
        var cart = new Cart();
        cart.AddProduct(new Product { Name = "Laptop", Price = 15000, Stock = 10 });
        
        // Geçerli ürün eklendiğinde sepetteki ürün sayısı 1 artmalı (Pass)
        Assert.AreEqual(1, cart.Products.Count);
    }

    [Test]
    public void AddProduct_MultipleValidProducts_ShouldStoreAll()
    {
        var cart = new Cart();
        cart.AddProduct(new Product { Name = "Mouse", Price = 500 });
        cart.AddProduct(new Product { Name = "Klavye", Price = 1000 });
        
        // 2 ürün eklendiğinde liste 2 elemanlı olmalı (Pass)
        Assert.AreEqual(2, cart.Products.Count);
    }
}