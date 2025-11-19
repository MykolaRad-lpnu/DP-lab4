using Newtonsoft.Json;

namespace SharedData
{
    public class PatientData
    {
        [JsonProperty("patientID")]
        public string PatientID { get; init; }

        [JsonProperty("heartRate")]
        public int HeartRate { get; init; }

        [JsonProperty("systolicBP")]
        public int SystolicBP { get; init; }

        [JsonProperty("diastolicBP")]
        public int DiastolicBP { get; init; }

        [JsonProperty("temperature")]
        public double Temperature { get; init; }

        [JsonProperty("spO2")]
        public int SpO2 { get; init; }

        [JsonProperty("timestamp")]
        public DateTime Timestamp { get; init; }
    }
}