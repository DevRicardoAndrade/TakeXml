namespace TakeXml.Application
{
    public static class XmlFolders
    {
        private static string BasePath =>
            Path.Combine(AppContext.BaseDirectory, "XmlFiles");

        public static string PendingFiles =>
            Path.Combine(BasePath, "PendingFiles");

        public static string ProcessedFiles =>
            Path.Combine(BasePath, "ProcessedFiles");
    }
}