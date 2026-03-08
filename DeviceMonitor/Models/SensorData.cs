using System.Text.Json.Serialization;

namespace DeviceMonitor.Models
{
    public class SensorData
    {
        [JsonPropertyName("temperature")]
        public float Temperature { get; set; }

        [JsonPropertyName("humidity")]
        public float Humidity { get; set; }

        [JsonPropertyName("pressure")]
        public float Pressure { get; set; }
    }
}
