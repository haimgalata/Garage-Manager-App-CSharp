using Ex03.GarageLogic.Energy;

namespace Ex03.GarageLogic.Vehicles
{
    public class ElectricCar : Car
    {
        private const float k_MaxBatteryHours = 5.2f;

        public ElectricCar(string i_LicenseId, string i_ModelName)
            : base(i_LicenseId, i_ModelName, new BatteryEnergy(k_MaxBatteryHours))
        {
        }
    }
}
