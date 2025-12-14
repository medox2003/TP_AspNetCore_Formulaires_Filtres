namespace TP_AspNetCore_Formulaires_Filtres.Models
{
    public class LogEntry
    {
        public DateTime Timestamp { get; set; }
        public string UserLogin { get; set; } = string.Empty;
        public string ControllerName { get; set; } = string.Empty;
        public string ActionName { get; set; } = string.Empty;
    }
}