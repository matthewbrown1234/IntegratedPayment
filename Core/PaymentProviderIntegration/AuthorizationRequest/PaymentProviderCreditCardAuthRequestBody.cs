using System.Xml.Serialization;
using IntegratedPayment.Core.Serializers;
using IntegratedPayment.Core.Utilities;

namespace IntegratedPayment.Core.PaymentProviderIntegration.AuthorizationRequest;

[Serializable]
[XmlRoot("POSRequest")]
public class PaymentProviderCreditCardAuthRequestBody
{
    [XmlElement("RequestType")] public string RequestType = "Auth";

    [XmlElement("DisableSAF")] public string DisableStoreAndForward { get; set; }

    [XmlElement("FloorLimit")]
    public string FloorLimit { get; set; }

    [XmlElement("AllowPartial")] public string AllowPartialPayment { get; set; }

    [XmlElement("StoreId")] public string PaymentProviderStoreId { get; set; }

    [XmlElement("TerminalId")] public string TerminalId { get; set; }

    [XmlElement("RequestGuid")] public Guid RequestGuid { get; set; }

    [XmlElement("MerchantReferenceCode")] public Guid MerchantReferenceCode { get; set; }

    [XmlElement("ClientEnvironment")] public string ClientEnvironment { get; set; }

    [XmlElement("LaneId")] public int LaneId { get; set; }

    [XmlElement("WorkstationId")] public string WorkstationId { get; set; }

    [XmlElement("InvoiceNumber")] public int InvoiceNumber { get; set; }

    [XmlElement("ChargeAmount")]
    public string ChargeAmount { get; set; }

    [XmlElement("TaxAmount")]
    public string TaxAmount { get; set; }

    [XmlArray("Items")]
    [XmlArrayItem("Item")]
    public List<PaymentProviderItem> Items { get; set; }

    private PaymentProviderCreditCardAuthRequestBody(
        string disableStoreAndForward,
        string floorLimit,
        string allowPartialPayment,
        string paymentProviderStoreId,
        string terminalId,
        Guid requestGuid,
        Guid merchantReferenceCode,
        string clientEnvironment,
        int laneId,
        string workstationId,
        int invoiceNumber,
        string chargeAmount,
        string taxAmount,
        List<PaymentProviderItem> items
    )
    {
        DisableStoreAndForward = disableStoreAndForward;
        FloorLimit = floorLimit;
        AllowPartialPayment = allowPartialPayment;
        PaymentProviderStoreId = paymentProviderStoreId;
        TerminalId = terminalId;
        RequestGuid = requestGuid;
        MerchantReferenceCode = merchantReferenceCode;
        ClientEnvironment = clientEnvironment;
        LaneId = laneId;
        WorkstationId = workstationId;
        InvoiceNumber = invoiceNumber;
        ChargeAmount = chargeAmount;
        TaxAmount = taxAmount;
        Items = items;
    }

    // Note: this is needed for XML Serialization
    public PaymentProviderCreditCardAuthRequestBody()
    {
    }

    public string ToXml()
    {
        return CustomXmlSerializer.Serialize(this);
    }


    public static PaymentProviderCreditCardAuthRequestBody Build(
        string paymentProviderStoreId,
        string terminalId,
        Guid requestGuid,
        Guid merchantReferenceCode,
        string clientEnvironment,
        int laneId,
        string workstationId,
        int invoiceNumber,
        decimal chargeAmount,
        decimal taxAmount,
        List<PaymentProviderItem> items,
        bool disableStoreAndForward = true,
        bool allowPartialApprovals = true,
        decimal floorLimit = 0.00M
    )
    {
        return new PaymentProviderCreditCardAuthRequestBody(
            disableStoreAndForward: disableStoreAndForward ? "Y" : "N",
            floorLimit: floorLimit.RoundDown(2).ToString("F2"),
            allowPartialPayment: allowPartialApprovals ? "Y" : "N",
            paymentProviderStoreId: paymentProviderStoreId,
            terminalId: terminalId,
            requestGuid: requestGuid,
            merchantReferenceCode: merchantReferenceCode,
            clientEnvironment: clientEnvironment,
            laneId: laneId,
            workstationId: workstationId,
            invoiceNumber: invoiceNumber,
            chargeAmount: chargeAmount.RoundDown(2).ToString("F2"),
            taxAmount: taxAmount.RoundDown(2).ToString("F2"),
            items: items
        );
    }
};

