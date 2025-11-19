using Microsoft.AspNetCore.SignalR.Client;
using Newtonsoft.Json;
using SharedData;

namespace MedicalSimulator
{
    public class MedicalSimulator
    {
        private HubConnection _hubConnection;
        private readonly Random _random = new();
        private readonly string[] _patientIDs = { "P-101", "P-102", "P-103" };
        private const string ServerUrl = "http://localhost:5000/vitalSignsHub";

        private const int CalmDurationMin = 15;
        private const int CalmDurationMax = 30;
        private const int CrisisDurationMin = 5;
        private const int CrisisDurationMax = 10;

        private readonly Dictionary<string, bool> _crisisState = new();
        private readonly Dictionary<string, int> _crisisTimer = new();
        private readonly Dictionary<string, int> _calmTimer = new();

        private readonly struct VitalsRange
        {
            public (int Min, int Max) HeartRate { get; init; }
            public (int Min, int Max) Systolic { get; init; }
            public (int Min, int Max) Diastolic { get; init; }
            public (double Min, double Max) Temp { get; init; }
            public (int Min, int Max) SpO2 { get; init; }
        }

        private static readonly VitalsRange CalmRange = new()
        {
            HeartRate = (70, 95),
            Systolic = (110, 130),
            Diastolic = (70, 85),
            Temp = (36.4, 37.2),
            SpO2 = (96, 100)
        };

        private static readonly VitalsRange CrisisRange = new()
        {
            HeartRate = (125, 160),
            Systolic = (75, 95),
            Diastolic = (45, 60),
            Temp = (37.8, 39.5),
            SpO2 = (85, 94)
        };

        public void InitializeConnection()
        {
            Console.WriteLine("Initializing connection to SignalR Hub...");

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(ServerUrl)
                .Build();

            _hubConnection.On<string>("ReceiveMessage", (message) =>
            {
                Console.WriteLine("[HUB MESSAGE] " + message);
            });

            foreach (var id in _patientIDs)
            {
                _crisisState[id] = false;
                _crisisTimer[id] = 0;
                _calmTimer[id] = _random.Next(CalmDurationMin, CalmDurationMax + 1);
            }
        }

        public async Task StartConnectionAsync()
        {
            try
            {
                await _hubConnection.StartAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to hub: {ex.Message}. Check if server is running.");
            }
        }

        public async Task StartSimulation()
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
            Console.WriteLine("Press any key to stop sending messages...");

            while (!Console.KeyAvailable)
            {
                await timer.WaitForNextTickAsync();

                foreach (var id in _patientIDs)
                {
                    var data = GeneratePatientData(id);
                    var dataJson = JsonConvert.SerializeObject(data);

                    await _hubConnection.InvokeAsync("ProcessData", dataJson);
                }
            }
            Console.ReadKey(true);
        }

        public async Task CloseConnectionAsync()
        {
            if (_hubConnection != null)
            {
                await _hubConnection.DisposeAsync();
            }
        }

        private bool UpdateCrisisState(string id)
        {
            if (!_crisisState[id])
            {
                _calmTimer[id]--;
                if (_calmTimer[id] <= 0)
                {
                    _crisisState[id] = true;
                    _crisisTimer[id] = _random.Next(CrisisDurationMin, CrisisDurationMax + 1);
                    _calmTimer[id] = _random.Next(CalmDurationMin, CalmDurationMax + 1);
                }
            }
            else
            {
                _crisisTimer[id]--;
                if (_crisisTimer[id] <= 0)
                {
                    _crisisState[id] = false;
                }
            }
            return _crisisState[id];
        }

        private PatientData GeneratePatientData(string id)
        {
            bool crisis = UpdateCrisisState(id);
            var range = crisis ? CrisisRange : CalmRange;

            int heartRate = _random.Next(range.HeartRate.Min, range.HeartRate.Max + 1);
            int systolic = _random.Next(range.Systolic.Min, range.Systolic.Max + 1);
            int diastolic = _random.Next(range.Diastolic.Min, range.Diastolic.Max + 1);
            int spo2 = _random.Next(range.SpO2.Min, range.SpO2.Max + 1);

            double temp = range.Temp.Min + _random.NextDouble() * (range.Temp.Max - range.Temp.Min);

            return new PatientData
            {
                PatientID = id,
                HeartRate = heartRate,
                SystolicBP = systolic,
                DiastolicBP = diastolic,
                Temperature = Math.Round(temp, 1),
                SpO2 = spo2,
                Timestamp = DateTime.Now
            };
        }
    }
}