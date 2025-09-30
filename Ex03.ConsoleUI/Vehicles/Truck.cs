using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic.Vehicles
{
    public class Truck : Vehicle
    {
        private const int k_NumWheels = 16;
        private const float k_MaxWheelPressure = 28f;
        private const float k_MaxFuel = 140f;

        public bool HasCooledCargo { get; set; }
        public float CargoVolume { get; set; }

        public Truck(string i_LicenseId, string i_ModelName)
            : base(i_LicenseId, i_ModelName, k_NumWheels, k_MaxWheelPressure, new FuelEnergy(k_MaxFuel, eFuelType.Soler))
        {
        }
    }
}
