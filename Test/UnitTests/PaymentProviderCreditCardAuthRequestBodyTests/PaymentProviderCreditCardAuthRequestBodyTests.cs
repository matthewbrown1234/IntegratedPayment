using System.Xml.Linq;
using System.Xml.XPath;
using FluentAssertions;
using IntegratedPayment.Core.PaymentProviderIntegration.AuthorizationRequest;
using Xunit.Abstractions;

namespace Test.UnitTests.PaymentProviderCreditCardAuthRequestBodyTests;

using System;
using System.Collections.Generic;
using Xunit;

public class PaymentProviderCreditCardAuthRequestBodyTests
{
    private readonly ITestOutputHelper _output;

    public PaymentProviderCreditCardAuthRequestBodyTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void ToXml_ShouldSerializeObjectToXmlStringWithCorrectValues()
    {
        // Arrange
        var requestBody = CreateSampleRequestBody();

        // Act
        var xmlString = requestBody.ToXml();


        // Assert
        Assert.NotNull(xmlString);
        _output.WriteLine(xmlString);

        var xDocument = XDocument.Parse(xmlString);

        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("RequestType").Which.Should().HaveValue("Auth");

        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("DisableSAF").Which.Should().HaveValue("N");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("FloorLimit").Which.Should().HaveValue("120.22");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("AllowPartial").Which.Should().HaveValue("Y");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("StoreId").Which.Should().HaveValue("Store123");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("TerminalId").Which.Should().HaveValue("Terminal456");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("RequestGuid").Which.Should()
            .HaveValue("b40f3e01-0683-49f1-9a41-743c58f574e4");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("MerchantReferenceCode").Which.Should()
            .HaveValue("44444444-0683-49f1-9a41-743c58f574e4");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("ClientEnvironment").Which.Should().HaveValue("5.25");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("LaneId").Which.Should().HaveValue("1");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("WorkstationId").Which.Should().HaveValue("Workstation789");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("InvoiceNumber").Which.Should().HaveValue("123");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("ChargeAmount").Which.Should().HaveValue("50.22");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("TaxAmount").Which.Should().HaveValue("5.22");
        xDocument.Should().HaveRoot("POSRequest").Which.Should()
            .HaveElement("Items").Which.Should().NotBeNull();

        const string itemNamespace = "http://example.com/";

        var itemOne = xDocument.XPathSelectElement("/POSRequest/Items/Item[1]");
        itemOne.Should().HaveElement(XName.Get("productSKU", itemNamespace))
            .Which.Should().HaveValue("123");
        itemOne.Should().HaveElement(XName.Get("productName", itemNamespace))
            .Which.Should().HaveValue("Test Product 1");
        itemOne.Should()
            .HaveElement(XName.Get("productDescription", itemNamespace)).Which
            .Should().HaveValue("Test Product Description 1");
        itemOne.Should().HaveElement(XName.Get("quantity", itemNamespace)).Which
            .Should().HaveValue("1.00");
        itemOne.Should().HaveElement(XName.Get("unitPrice", itemNamespace)).Which
            .Should().HaveValue("50.22");
        itemOne.Should().HaveElement(XName.Get("totalAmount", itemNamespace))
            .Which.Should().HaveValue("50.22");
        itemOne.Should().HaveElement(XName.Get("taxAmount", itemNamespace)).Which
            .Should().HaveValue("5.22");
        itemOne.Should().HaveElement(XName.Get("discountAmount", itemNamespace))
            .Which.Should().HaveValue("10.00");
        itemOne.Should().HaveElement(XName.Get("promoCode", itemNamespace)).Which
            .Should().HaveValue("Test Promo Code 1");
        itemOne.Should().HaveElement(XName.Get("origUnitPrice", itemNamespace))
            .Which.Should().HaveValue("50.22");
        itemOne.Should().HaveElement(XName.Get("origTotalAmount", itemNamespace))
            .Which.Should().HaveValue("50.22");
        itemOne.Should().HaveElement(XName.Get("saleCode", itemNamespace)).Which
            .Should().HaveValue("S");

        var itemTwo = xDocument.XPathSelectElement("/POSRequest/Items/Item[2]");
        itemTwo.Should().HaveElement(XName.Get("productSKU", itemNamespace))
            .Which.Should().HaveValue("222");
        itemTwo.Should().HaveElement(XName.Get("productName", itemNamespace))
            .Which.Should().HaveValue("Test Product 2");
        itemTwo.Should().HaveElement(XName.Get("productDescription", itemNamespace))
            .Which.Should().HaveValue("Test Product Description 2");
        itemTwo.Should().HaveElement(XName.Get("quantity", itemNamespace)).Which.Should()
            .HaveValue("2.00");
        itemTwo.Should().HaveElement(XName.Get("unitPrice", itemNamespace)).Which.Should().HaveValue("5.00");
        itemTwo.Should().HaveElement(XName.Get("totalAmount", itemNamespace)).Which.Should().HaveValue("5.00");
        itemTwo.Should().HaveElement(XName.Get("taxAmount", itemNamespace)).Which.Should().HaveValue("0.00");
        itemTwo.Should().HaveElement(XName.Get("discountAmount", itemNamespace)).Which.Should().HaveValue("0.00");
        itemTwo.Should().HaveElement(XName.Get("promoCode", itemNamespace)).Which.Should().HaveValue("");
        itemTwo.Should().HaveElement(XName.Get("origUnitPrice", itemNamespace)).Which.Should().HaveValue("0.21");
        itemTwo.Should().HaveElement(XName.Get("origTotalAmount", itemNamespace)).Which.Should().HaveValue("0.21");
        itemTwo.Should().HaveElement(XName.Get("saleCode", itemNamespace)).Which.Should().HaveValue("S");
    }

    [Fact]
    public void Build_ShouldCreateRequestBodyWithDefaultValues()
    {
        // Arrange
        var paymentProviderStoreId = "Store123";
        var terminalId = "Terminal456";
        var requestGuid = Guid.NewGuid();
        var merchantReferenceCode = Guid.NewGuid();
        var clientEnvironment = "TestEnvironment";
        var laneId = 1;
        var workstationId = "Workstation789";
        var invoiceNumber = 123;
        var chargeAmount = 50.00M;
        var taxAmount = 5.00M;
        var items = new List<PaymentProviderItem> { new PaymentProviderItem() };

        // Act
        var requestBody = PaymentProviderCreditCardAuthRequestBody.Build(
            paymentProviderStoreId, terminalId, requestGuid, merchantReferenceCode,
            clientEnvironment, laneId, workstationId, invoiceNumber,
            chargeAmount, taxAmount, items
        );

        // Assert
        Assert.NotNull(requestBody);
        Assert.Equal("Y", requestBody.DisableStoreAndForward);
        Assert.Equal("Y", requestBody.AllowPartialPayment);
        Assert.Equal("0.00", requestBody.FloorLimit);
    }

    [Fact]
    public void Build_ShouldCreateUseTwoDecimalPlacesAndRoundDownForValues()
    {
        // Arrange
        var paymentProviderStoreId = "Store123";
        var terminalId = "Terminal456";
        var requestGuid = Guid.NewGuid();
        var merchantReferenceCode = Guid.NewGuid();
        var clientEnvironment = "TestEnvironment";
        var laneId = 1;
        var workstationId = "Workstation789";
        var invoiceNumber = 123;
        var chargeAmount = 50.00M;
        var taxAmount = 0.000M;
        var disableStoreAndForward = false;
        var allowPartialApprovals = false;
        var floorLimit = 120.221M;
        var itemOne = PaymentProviderItem.Build(
            productSku: 123,
            productName: "Test Product 1",
            productDescription: "Test Product Description 1",
            quantity: 1M,
            unitPrice: 50.226M,
            totalAmount: 50.221M,
            taxAmount: 5.221M,
            discountAmount: 10.00M,
            promoCode: "Test Promo Code 1",
            origUnitPrice: 50.221M,
            origTotalAmount: 50.221M
        );
        var items = new List<PaymentProviderItem> { itemOne };

        // Act
        var requestBody = PaymentProviderCreditCardAuthRequestBody.Build(
            paymentProviderStoreId, terminalId, requestGuid, merchantReferenceCode,
            clientEnvironment, laneId, workstationId, invoiceNumber,
            chargeAmount, taxAmount, items, disableStoreAndForward, allowPartialApprovals,
            floorLimit
        );

        // Assert
        Assert.NotNull(requestBody);
        Assert.Equal("50.00", requestBody.ChargeAmount);
        Assert.Equal("0.00", requestBody.TaxAmount);
        Assert.Equal("N", requestBody.DisableStoreAndForward);
        Assert.Equal("N", requestBody.AllowPartialPayment);
        Assert.Equal("120.22", requestBody.FloorLimit);

        Assert.Equal("50.22", requestBody.Items[0].UnitPrice);
        Assert.Equal("50.22", requestBody.Items[0].TotalAmount);
        Assert.Equal("5.22", requestBody.Items[0].TaxAmount);
        Assert.Equal("10.00", requestBody.Items[0].DiscountAmount);
        Assert.Equal("50.22", requestBody.Items[0].OrigUnitPrice);
        Assert.Equal("50.22", requestBody.Items[0].OrigTotalAmount);
    }

    private static PaymentProviderCreditCardAuthRequestBody CreateSampleRequestBody()
    {
        var itemOne = PaymentProviderItem.Build(
            productSku: 123,
            productName: "Test Product 1",
            productDescription: "Test Product Description 1",
            quantity: 1,
            unitPrice: 50.221M,
            totalAmount: 50.221M,
            taxAmount: 5.221M,
            discountAmount: 10.00M,
            promoCode: "Test Promo Code 1",
            origUnitPrice: 50.221M,
            origTotalAmount: 50.221M
        );
        var itemTwo = PaymentProviderItem.Build(
            productSku: 222,
            productName: "Test Product 2",
            productDescription: "Test Product Description 2",
            quantity: 2,
            unitPrice: 5.00M,
            totalAmount: 5.00M,
            taxAmount: 0.00M,
            discountAmount: 0.00M,
            promoCode: "",
            origUnitPrice: 0.21M,
            origTotalAmount: 0.21M
        );
        return PaymentProviderCreditCardAuthRequestBody.Build(
            paymentProviderStoreId: "Store123",
            terminalId: "Terminal456",
            requestGuid: Guid.Parse("b40f3e01-0683-49f1-9a41-743c58f574e4"),
            merchantReferenceCode: Guid.Parse("44444444-0683-49f1-9a41-743c58f574e4"),
            clientEnvironment: "5.25",
            laneId: 1,
            workstationId: "Workstation789",
            invoiceNumber: 123,
            chargeAmount: 50.221M,
            taxAmount: 5.221M,
            items: new List<PaymentProviderItem> { itemOne, itemTwo },
            floorLimit: 120.221M,
            allowPartialApprovals: true,
            disableStoreAndForward: false
        );
    }
}
