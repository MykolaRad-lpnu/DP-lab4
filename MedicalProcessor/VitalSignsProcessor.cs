using SharedData;
using System.Reactive.Linq;

namespace MedicalProcessor
{
    public static class VitalSignsProcessor
    {
        private static AlertSeverity CalculateSeverity(PatientData d, double map)
        {
            bool isCritical =
                (d.HeartRate > 150) ||
                (map < 65) ||
                (d.Temperature >= 39.5) ||
                (d.SpO2 < 90);

            if (isCritical) return AlertSeverity.Critical;

            bool isDeteriorating =
                (d.HeartRate > 110 && d.HeartRate <= 150) ||
                (map < 70) ||
                (d.Temperature >= 37.8 && d.Temperature < 39.5) ||
                (d.SpO2 >= 90 && d.SpO2 <= 94);

            if (isDeteriorating) return AlertSeverity.Deteriorating;

            return AlertSeverity.Normal;
        }

        public static void InitializeProcessor()
        {
            var patientsStream = VitalSignsHub.PatientDataSubject.GroupBy(d => d.PatientID);

            var allAlerts = patientsStream
                .Select(ProcessPatientStream) 
                .Merge(); 

            AlertDisplay.SubscribeToAlerts(allAlerts);

            patientsStream.Subscribe(patientStream =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n--- Моніторинг розпочато для Пацієнта ID: {patientStream.Key} ---");
                Console.ResetColor();
            });
        }

        private static IObservable<Alert?> ProcessPatientStream(IGroupedObservable<string, PatientData> patientStream)
        {
            string patientID = patientStream.Key;

            var stateCalc = patientStream
                .Select(d =>
                {
                    var map = (d.SystolicBP + 2 * d.DiastolicBP) / 3.0;
                    var severity = CalculateSeverity(d, map);

                    return new PatientState
                    {
                        PatientID = d.PatientID,
                        HeartRate = d.HeartRate,
                        SystolicBP = d.SystolicBP,
                        DiastolicBP = d.DiastolicBP,
                        Temperature = d.Temperature,
                        SpO2 = d.SpO2,
                        MAP = map,
                        Severity = severity,
                        Timestamp = d.Timestamp
                    };
                })
                .Publish() 
                .RefCount(); 


            var liveAlerts = stateCalc
                .Sample(TimeSpan.FromSeconds(1)) 
                .Select(d => new Alert
                {
                    PatientID = d.PatientID,
                    Severity = AlertSeverity.Info,
                    Title = "LIVE Vitals",
                    Message = $"HR={d.HeartRate}, BP={d.SystolicBP}/{d.DiastolicBP}, T={d.Temperature:F1}, SpO2={d.SpO2}% (MAP={d.MAP:F0})",
                    Timestamp = d.Timestamp
                });

            var distinctStateAlerts = stateCalc
                .Skip(10)
                .DistinctUntilChanged(x => x.Severity)
                .Throttle(TimeSpan.FromSeconds(3))
                .Select(x =>
                {
                    string message = $"HR={x.HeartRate}, BP={x.SystolicBP}/{x.DiastolicBP}, T={x.Temperature:F1}, SpO2={x.SpO2}% (MAP={x.MAP:F0})";
                    string title;

                    switch (x.Severity)
                    {
                        case AlertSeverity.Critical:
                            title = "КРИТИЧНИЙ СТАН";
                            break;
                        case AlertSeverity.Deteriorating:
                            title = "ПОГІРШЕННЯ";
                            break;
                        case AlertSeverity.Normal:
                            title = "НОРМА";
                            break;
                        default:
                            return null;
                    }

                    return new Alert
                    {
                        PatientID = x.PatientID,
                        Severity = x.Severity,
                        Title = title,
                        Message = message,
                        Timestamp = x.Timestamp
                    };
                })
                .Where(a => a != null); 

            var intensityAlerts = patientStream
                .Buffer(TimeSpan.FromSeconds(30))
                .Where(buf => buf.Count > 0)
                .Select(buf => new { AvgHR = buf.Average(b => b.HeartRate) })
                .Where(x => x.AvgHR > 95)
                .Select(x => new Alert
                {
                    PatientID = patientID,
                    Severity = AlertSeverity.Info,
                    Title = "ТРЕНД: Підвищена Інтенсивність",
                    Message = $"Середній HR за 30с = {x.AvgHR:F1} (перевищує 95)",
                    Timestamp = DateTime.Now
                });


            return Observable.Merge(
                liveAlerts,
                distinctStateAlerts,
                intensityAlerts
            );
        }
    }
}