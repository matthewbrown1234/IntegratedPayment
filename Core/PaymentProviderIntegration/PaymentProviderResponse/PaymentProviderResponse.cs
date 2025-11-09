using System.Xml.Serialization;

namespace IntegratedPayment.Core.PaymentProviderIntegration.PaymentProviderResponse;

[Serializable]
[XmlRoot("POSResponse")]
public class PaymentProviderResponse
{
    public PaymentProviderDecision Decision { get; set; }

    public int ErrorCode { get; set; }

    public string? Message { get; set; }

    public string? RequestId { get; set; }

    public string? TransactionId { get; set; }

    public Guid RequestGuid { get; set; }

    public decimal? AccountBalance { get; set; }

    public decimal? ApprovedAmount { get; set; }

    public string? ApprovalCode { get; set; }

    public string? Token { get; set; }

    public string? MaskedCardNumber { get; set; }

    public string? CardType { get; set; }

    public string? NameOnCard { get; set; }

    public string? IssuerName { get; set; }

    public string? MerchantReferenceCode { get; set; }

    public string? EmvTagData { get; set; }

    public string? Signature { get; set; }

    public string? TokenExpiration { get; set; }

    public string? AvsCode { get; set; }

    public string? CvCode { get; set; }

    [XmlElement("DCCAccepted")] public string? DccAccepted { get; set; }

    public string? ReceiptText { get; set; }

    public string? EntryMode { get; set; }

    public string? PinVerified { get; set; }

    public string? Network { get; set; }

    public string? NetworkProgramId { get; set; }

    public string? ReconciliationId { get; set; }

    [XmlElement("emvAID")] public string? EmvAid { get; set; }

    [XmlElement("emvTVR")] public string? EmvTvr { get; set; }

    [XmlElement("emvIAD")] public string? EmvIad { get; set; }

    [XmlElement("emvTSI")] public string? EmvTsi { get; set; }

    [XmlElement("emvARC")] public string? EmvArc { get; set; }

    public string? ChipData { get; set; }

    [XmlElement("prevRequestId")] public string? PrevRequestId { get; set; }

    public string? MsrType { get; set; }

    public string? Track1 { get; set; }

    public string? Track2 { get; set; }

    public bool? DeviceVerified { get; set; }

    public bool? SignatureRequired { get; set; }

    public string MessageSuffix()
    {
        return ErrorCode switch
        {
            3022 when Message == "Declined - Exceeds floor limit" =>
                ": Declined - Maximum Offline Transaction Amount Exceeded",
            3022 when Message == "Declined - Offline and DisableSAF was true" =>
                ": Declined - Payment Processor Unreachable and Offline Processing is not Enabled",
            _ => Message != null ? $": {Message}" : "",
        };
    }

    public bool Accepted()
    {
        return Decision == PaymentProviderDecision.Accepted;
    }

    private bool BankDeclineOrFundDecline()
    {
        return Decision == PaymentProviderDecision.Rejected &&
               ErrorCode is 3138 or 203 or 204 or 210 or 220;
    }

    private bool DeclinedBecauseOfOverOfflineFloorLimit()
    {
        return Decision == PaymentProviderDecision.Rejected && ErrorCode == 3022;
    }

    public bool IsActualDecline()
    {
        return BankDeclineOrFundDecline() || DeclinedBecauseOfOverOfflineFloorLimit();
    }
}

public enum PaymentProviderDecision
{
    [XmlEnum("A")]
    Accepted,
    [XmlEnum("R")]
    Rejected,
    [XmlEnum("F")]
    Failed,
    [XmlEnum("E")]
    Error,
}
