using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic.Vehicles
{
    public abstract class Car : Vehicle
    {
        protected const int k_NumWheels = 5;
        protected const float k_MaxWheelPressure = 33f;

        public eCarColor Color { get; set; }
        public int NumberOfDoors { get; set; }

        protected Car(string i_LicenseId, string i_ModelName, EnergySource i_Energy)
            : base(i_LicenseId, i_ModelName, k_NumWheels, k_MaxWheelPressure, i_Energy)
        {
        }
    }
}
