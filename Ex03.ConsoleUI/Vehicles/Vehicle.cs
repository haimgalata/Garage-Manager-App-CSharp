using System.Collections.Generic;
using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Wheels;

namespace Ex03.GarageLogic.Vehicles
{
    public abstract class Vehicle
    {
        private readonly string r_LicenseId;
        private readonly string r_ModelName;
        protected readonly List<Wheel> r_Wheels;
        protected readonly EnergySource r_Energy;

        protected Vehicle(string i_LicenseId, string i_ModelName, int i_NumWheels, float i_MaxWheelPressure, EnergySource i_Energy)
        {
            r_LicenseId = i_LicenseId;
            r_ModelName = i_ModelName;
            r_Wheels = new List<Wheel>(i_NumWheels);
            r_Energy = i_Energy;
          
            for (int i = 0; i < i_NumWheels; i++)
            {
                r_Wheels.Add(new Wheel("", i_MaxWheelPressure));
            }
        }

        public string LicenseId
        {
            get 
            {
                return r_LicenseId;
            }
        }

        public string ModelName
        {
            get
            {
                return r_ModelName;
            }
        }

        public List<Wheel> Wheels
        {
            get
            {
                return r_Wheels;
            }
        }

        public EnergySource Energy
        {
            get
            {
                return r_Energy;
            }
        }

        public void InflateAllToMax()
        {
            foreach (Wheel wheel in r_Wheels)
            {
                wheel.InflateToMax();
            }
        }
    }
}
