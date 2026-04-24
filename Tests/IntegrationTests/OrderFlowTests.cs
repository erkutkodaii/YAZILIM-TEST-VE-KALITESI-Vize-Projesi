using NUnit.Framework;
using Core;

namespace Tests.IntegrationTests;

public class OrderFlowTests
{
    [Test]
    public void PlaceOrder_WithEmptyCart_ShouldReturnFalse()
    {
        var cart = new Cart();
        var service = new OrderService();
        
        // Sepet boşken sipariş geçmemeli ama bug yüzünden geçecek ve test Fail olacak (Integration Test)
        bool result = service.PlaceOrder(cart, "CreditCard");
        Assert.IsFalse(result, "Boş sepetle sipariş verilmemeliydi!");
    }

    [Test]
    public void PlaceOrder_WithInvalidPaymentMethod_ShouldReturnFalse()
    {
        var cart = new Cart();
        var service = new OrderService();
        
        // Kredi kartı dışındaki ödeme yöntemleri reddedilmeli (Pass)
        bool result = service.PlaceOrder(cart, "BankTransfer");
        Assert.IsFalse(result);
    }

    [Test]
    public void PlaceOrder_WithValidPaymentMethod_ShouldReturnTrue()
    {
        var cart = new Cart();
        cart.AddProduct(new Product { Name = "Kulaklık", Price = 2000 });
        var service = new OrderService();
        
        // Doğru ödeme yöntemiyle sipariş onaylanmalı (Pass)
        bool result = service.PlaceOrder(cart, "CreditCard");
        Assert.IsTrue(result);
    }
}