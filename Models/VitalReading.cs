namespace HospitalSingletonApp.Models
{
    public class VitalReading
    {
        public int Id { get; set; }
        public DateTime MeasuredAt { get; set; }
        public int HeartRate { get; set; } // bpm
        public int Systolic { get; set; }  // mmHg
        public int Diastolic { get; set; } // mmHg
        public double Temperature { get; set; } // Celsius

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
    }
}
