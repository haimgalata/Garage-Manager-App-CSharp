using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic.Vehicles
{
    public abstract class Motorcycle : Vehicle
    {
        protected const int k_NumWheels = 2;
        protected const float k_MaxWheelPressure = 29f;

        public eLicenseType LicenseType { get; set; }
        public int EngineVolume { get; set; }

        protected Motorcycle(string i_LicenseId, string i_ModelName, EnergySource i_Energy)
            : base(i_LicenseId, i_ModelName, k_NumWheels, k_MaxWheelPressure, i_Energy)
        {
        }
    }
}
