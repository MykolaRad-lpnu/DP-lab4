using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using SharedData;
using System.Reactive.Subjects;

namespace MedicalProcessor
{
    public class VitalSignsHub : Hub
    {
        public static readonly ISubject<PatientData> PatientDataSubject = new Subject<PatientData>();

        public async Task ProcessData(string message)
        {
            var data = JsonConvert.DeserializeObject<PatientData>(message);
            PatientDataSubject.OnNext(data);
        }
    }
}
