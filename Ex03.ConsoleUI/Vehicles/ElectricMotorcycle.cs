using Ex03.GarageLogic.Energy;

namespace Ex03.GarageLogic.Vehicles
{
    public class ElectricMotorcycle : Motorcycle
    {
        private const float k_MaxBatteryHours = 3.4f;

        public ElectricMotorcycle(string i_LicenseId, string i_ModelName)
            : base(i_LicenseId, i_ModelName, new BatteryEnergy(k_MaxBatteryHours))
        {
        }
    }
}
