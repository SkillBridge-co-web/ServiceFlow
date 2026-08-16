namespace ServiceFlow.Web.Settings
{
    public class EmailSettings
    {
        public string SenderEmail { get; set; }
            = string.Empty;

        public string SenderPassword { get; set; }
            = string.Empty;

        public string SmtpServer { get; set; }
            = string.Empty;

        public int SmtpPort { get; set; }
    }
}