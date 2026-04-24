# Yazılım Test ve Kalitesi - Vize Projesi Raporu

Bu projede basit bir e-ticaret sisteminin Core kurgusu yapılmış ve NUnit kullanılarak White Box, Black Box ve Integration testleri yazılmıştır. Sistemde bilerek bırakılan mantıksal hatalar (bug'lar) testler aracılığıyla tespit edilmiştir.

## Test Senaryoları (Toplam 10 Case)

### Başarılı (Pass) Olan Testler
Sistemin beklenen standart durumlarda doğru çalıştığını doğrulayan testlerdir:
1. **AddProduct_WithValidProduct_ShouldIncreaseProductCount:** Geçerli bir ürün eklendiğinde sepetteki ürün sayısı doğru şekilde artıyor.
2. **AddProduct_MultipleValidProducts_ShouldStoreAll:** Birden fazla geçerli ürün sepete sorunsuz ekleniyor.
3. **CalculateTotal_WithEmptyCart_ShouldReturnZero:** Boş sepetin toplam tutarı 0 olarak doğru hesaplanıyor.
4. **CalculateTotal_WithTwoProducts_ShouldReturnExactSum:** Sepette 3'ten az ürün olduğunda fiyat toplamı doğru çalışıyor.
5. **CalculateTotal_WithThreeProducts_ShouldReturnExactSum:** Sınır değer (Gray Box) olan 3 ürün sepete eklendiğinde toplam doğru hesaplanıyor.
6. **PlaceOrder_WithInvalidPaymentMethod_ShouldReturnFalse:** Kredi kartı dışındaki geçersiz ödeme yöntemleri sistem tarafından reddediliyor.
7. **PlaceOrder_WithValidPaymentMethod_ShouldReturnTrue:** Geçerli ödeme yöntemi ile standart sipariş başarıyla onaylanıyor.

---

### Başarısız (Fail) Olan Testler ve Nedenleri
Sistemde bilerek bırakılan hataları yakalayan senaryolardır:

1. **AddProduct_WhenProductIsNull_ShouldThrowException (White Box Test)**
   * **Durum:** FAIL
   * **Neden:** `Cart.cs` içerisindeki `AddProduct` metodunda, gelen ürünün `null` olup olmadığı kontrol edilmiyor. Test, uygulamanın kontrollü bir şekilde hata fırlatmasını beklerken, kodda bu kontrol olmadığı için test başarısız oluyor.

2. **CalculateTotal_WithFourProducts_ShouldReturnSumOfAllPrices (Black Box Test)**
   * **Durum:** FAIL
   * **Neden:** `Cart.cs` içerisindeki `CalculateTotal` metodunda mantıksal bir hata var. Döngü sınırı belirlenirken sepette 3'ten fazla ürün varsa son ürünü işleme dahil etmiyor. 4 adet 10 TL'lik ürün eklendiğinde toplamın 40 TL olması gerekirken 30 TL dönüyor.

3. **PlaceOrder_WithEmptyCart_ShouldReturnFalse (Integration Test)**
   * **Durum:** FAIL
   * **Neden:** `OrderService.cs` içerisindeki `PlaceOrder` metodu, sepetin boş olup olmadığını kontrol etmeden sadece ödeme yöntemine bakarak siparişi onaylıyor. Test, boş sepetle siparişin reddedilmesini beklediği için başarısız oluyor.