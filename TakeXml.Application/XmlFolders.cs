namespace TakeXml.Application
{
    public static class XmlFolders
    {
        public static string PendingFiles => Path.Combine(AppContext.BaseDirectory, "XmlFiles\\PendingFiles");
        public static string ProcessedFiles => Path.Combine(AppContext.BaseDirectory, "XmlFiles\\ProcessedFiles");
    }
}
