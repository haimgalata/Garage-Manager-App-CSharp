using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Enums;

namespace Ex03.GarageLogic.Vehicles
{
    public class FuelCar : Car
    {
        private const float k_MaxFuel = 54f;

        public FuelCar(string i_LicenseId, string i_ModelName)
            : base(i_LicenseId, i_ModelName, new FuelEnergy(k_MaxFuel, eFuelType.Octan95))
        {
        }
    }
}
