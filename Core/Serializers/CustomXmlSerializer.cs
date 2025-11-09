using System.Xml;
using System.Xml.Serialization;

namespace IntegratedPayment.Core.Serializers;

public static class CustomXmlSerializer
{
    public static string Serialize<T>(T obj) where T : class, new()
    {
        if (obj == null)
        {
            throw new ArgumentNullException(nameof(obj));
        }

        var xmlSerializer = new XmlSerializer(typeof(T));
        using var stringWriter = new StringWriter();
        using var xmlTextWriter = new XmlTextWriter(stringWriter);
        xmlTextWriter.Formatting = Formatting.None;
        xmlSerializer.Serialize(xmlTextWriter, obj);
        return stringWriter.ToString();
    }
    public static TReturn? DeserializeXmlString<TReturn>(string xmlString) where TReturn : class, new()
    {
        var serializer = new XmlSerializer(typeof(TReturn));

        using var reader = new StringReader(xmlString);
        return (TReturn)serializer.Deserialize(reader);
    }
}
