using SharedData;

namespace MedicalProcessor;
public class PatientState : PatientData
{
    public double MAP { get; set; }
    public AlertSeverity Severity { get; set; }
}