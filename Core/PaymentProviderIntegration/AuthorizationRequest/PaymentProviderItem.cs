using System.Xml.Serialization;
using IntegratedPayment.Core.Utilities;

namespace IntegratedPayment.Core.PaymentProviderIntegration.AuthorizationRequest;

[Serializable]
[XmlRoot("Item")]
public class PaymentProviderItem
{
    // NOTE: This is a required constructor for the XML serializer, but we don't use it.
    public PaymentProviderItem()
    {
    }

    [XmlElement("productSKU", Namespace = "http://example.com/")]
    public int ProductSku { get; set; }

    [XmlElement("productName", Namespace = "http://example.com/")]
    public string ProductName { get; set; }

    [XmlElement("productDescription", Namespace = "http://example.com/")]
    public string ProductDescription { get; set; }

    [XmlElement("quantity", Namespace = "http://example.com/")]
    public string Quantity { get; set; }

    [XmlElement("unitPrice", Namespace = "http://example.com/")]
    public string UnitPrice { get; set; }

    [XmlElement("totalAmount", Namespace = "http://example.com/")]
    public string TotalAmount { get; set; }

    [XmlElement("taxAmount", Namespace = "http://example.com/")]
    public string TaxAmount { get; set; }

    [XmlElement("discountAmount", Namespace = "http://example.com/")]
    public string DiscountAmount { get; set; }

    [XmlElement("promoCode", Namespace = "http://example.com/")]
    public string PromoCode { get; set; }

    [XmlElement("origUnitPrice", Namespace = "http://example.com/")]
    public string OrigUnitPrice { get; set; }

    [XmlElement("origTotalAmount", Namespace = "http://example.com/")]
    public string OrigTotalAmount { get; set; }

    [XmlElement("saleCode", Namespace = "http://example.com/")]
    public string SaleCode = "S";

    public static PaymentProviderItem Build(
        int productSku,
        string productName,
        string productDescription,
        decimal quantity,
        decimal unitPrice,
        decimal totalAmount,
        decimal taxAmount,
        decimal discountAmount,
        string? promoCode,
        decimal origUnitPrice,
        decimal origTotalAmount
    )
    {
        return new PaymentProviderItem()
        {
            ProductSku = productSku,
            ProductName = productName,
            ProductDescription = productDescription,
            Quantity = quantity.RoundDown(2).ToString("F2"),
            UnitPrice = unitPrice.RoundDown(2).ToString("F2"),
            TotalAmount = totalAmount.RoundDown(2).ToString("F2"),
            TaxAmount = taxAmount.RoundDown(2).ToString("F2"),
            DiscountAmount = discountAmount.RoundDown(2).ToString("F2"),
            PromoCode = promoCode ?? "",
            OrigUnitPrice = origUnitPrice.RoundDown(2).ToString("F2"),
            OrigTotalAmount = origTotalAmount.RoundDown(2).ToString("F2")
        };
    }
}
