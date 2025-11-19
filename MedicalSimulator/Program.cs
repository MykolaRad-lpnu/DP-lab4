namespace MedicalSimulator
{
    public static class Program
    {
        static async Task Main(string[] args)
        {
            var medicalSimulator = new MedicalSimulator();

            try
            {
                medicalSimulator.InitializeConnection();
                await medicalSimulator.StartConnectionAsync();
                await medicalSimulator.StartSimulation();
                await medicalSimulator.CloseConnectionAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
