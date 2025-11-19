using SharedData;
using System.Reactive.Linq;

namespace MedicalProcessor
{
    public static class AlertDisplay
    {
        public static void SubscribeToAlerts(IObservable<Alert?> alertStream)
        {
            alertStream.Subscribe(alert =>
            {
                ConsoleColor color;

                switch (alert?.Severity)
                {
                    case AlertSeverity.Critical:
                        color = ConsoleColor.Red;
                        break;
                    case AlertSeverity.Deteriorating:
                        color = ConsoleColor.DarkYellow;
                        break;
                    case AlertSeverity.Normal:
                        color = ConsoleColor.Green;
                        break;
                    default:
                        if (alert!.Title.StartsWith("ТРЕНД"))
                        {
                            color = ConsoleColor.Cyan; 
                        }
                        else
                        {
                            color = ConsoleColor.DarkGray; 
                        }
                        break;
                }

                Console.ForegroundColor = color;

                string fullMessage;
                if (alert.Title == "LIVE Vitals")
                {
                    fullMessage = $"[{alert.Timestamp:T}] {alert.PatientID} | {alert.Message}";
                }
                else
                {
                    fullMessage = $"[{alert.PatientID}] {alert.Title}: {alert.Message}";
                }

                Console.WriteLine(fullMessage);
                Console.ResetColor();

                if (alert.Severity == AlertSeverity.Critical)
                {
                    Console.WriteLine("==================================================");
                }
            });
        }
    }
}