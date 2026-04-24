namespace Core;

public class OrderService
{
    public bool PlaceOrder(Cart cart, string paymentMethod)
    {
        // BUG 4: Boş sepetle siparişe izin verir.
        if (paymentMethod == "CreditCard") return true;
        return false;
    }
}