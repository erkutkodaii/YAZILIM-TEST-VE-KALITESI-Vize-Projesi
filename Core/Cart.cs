using System.Collections.Generic;

namespace Core;

public class Cart
{
    public List<Product> Products { get; private set; } = new List<Product>();

    public void AddProduct(Product product)
    {
        // BUG 1 & 2: Stok kontrolü yok ve Null referans kontrolü yok.
        Products.Add(product);
    }

    public decimal CalculateTotal()
    {
        // BUG 3: 3'ten fazla ürün varsa sonuncuyu toplama eklemez.
        decimal total = 0;
        int limit = Products.Count > 3 ? Products.Count - 1 : Products.Count;
        for (int i = 0; i < limit; i++)
        {
            total += Products[i].Price;
        }
        return total;
    }
}