namespace TakeXml.Application.Request
{
    public record UploadXmlRequest(string FileName, Stream Content, long Length);
}
