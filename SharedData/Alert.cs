namespace SharedData
{
    public enum AlertSeverity
    {
        Info,           
        Normal,        
        Deteriorating,  
        Critical        
    }
    public class Alert
    {
        public string PatientID { get; init; }
        public AlertSeverity Severity { get; init; }
        public string Title { get; init; }
        public string Message { get; init; }
        public DateTime Timestamp { get; init; }
    }
}