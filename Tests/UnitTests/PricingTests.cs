using NUnit.Framework;
using Core;

namespace Tests.UnitTests;

public class PricingTests
{
    [Test]
    public void CalculateTotal_WithFourProducts_ShouldReturnSumOfAllPrices()
    {
        var cart = new Cart();
        cart.AddProduct(new Product { Price = 10 });
        cart.AddProduct(new Product { Price = 10 });
        cart.AddProduct(new Product { Price = 10 });
        cart.AddProduct(new Product { Price = 10 });

        // Beklenen 40 ama bug yüzünden 30 dönecek ve test Fail olacak (Black Box Test)
        Assert.AreEqual(40, cart.CalculateTotal());
    }

    [Test]
    public void CalculateTotal_WithEmptyCart_ShouldReturnZero()
    {
        var cart = new Cart();
        // Boş sepetin toplam tutarı 0 olmalıdır (Pass)
        Assert.AreEqual(0, cart.CalculateTotal());
    }

    [Test]
    public void CalculateTotal_WithTwoProducts_ShouldReturnExactSum()
    {
        var cart = new Cart();
        cart.AddProduct(new Product { Price = 100 });
        cart.AddProduct(new Product { Price = 200 });
        
        // 3'ten az ürün olduğu için bug tetiklenmez, doğru hesaplar (Pass)
        Assert.AreEqual(300, cart.CalculateTotal());
    }

    [Test]
    public void CalculateTotal_WithThreeProducts_ShouldReturnExactSum()
    {
        var cart = new Cart();
        cart.AddProduct(new Product { Price = 50 });
        cart.AddProduct(new Product { Price = 50 });
        cart.AddProduct(new Product { Price = 50 });
        
        // Tam sınır değeri testi, doğru hesaplamalı (Pass - Gray Box)
        Assert.AreEqual(150, cart.CalculateTotal());
    }
}