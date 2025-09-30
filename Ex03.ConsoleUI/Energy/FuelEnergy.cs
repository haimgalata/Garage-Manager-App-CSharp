using Ex03.GarageLogic.Enums;
using System;

namespace Ex03.GarageLogic.Energy
{
    public class FuelEnergy : EnergySource
    {
        private readonly eFuelType r_FuelType;

        public FuelEnergy(float i_MaxAmount, eFuelType i_FuelType) : base(i_MaxAmount)
        {
            r_FuelType = i_FuelType;
        }

        public eFuelType FuelType
        {
            get 
            {
                return r_FuelType;
            }
        }

        public void Refuel(float i_Liters, eFuelType i_FuelType)
        {
            if (i_FuelType != r_FuelType)
            {
                throw new ArgumentException("Wrong fuel type");
            }

            float liters = i_Liters;
            if (liters <= 0f || m_CurrentAmount + liters > r_MaxAmount)
            {
                throw new Exceptions.ValueRangeException("Fuel liters out of range", 0f, r_MaxAmount - m_CurrentAmount);
            }

            m_CurrentAmount += liters;
        }
    }
}
