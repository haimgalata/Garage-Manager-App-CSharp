namespace Ex03.GarageLogic.Energy
{
    public class BatteryEnergy : EnergySource
    {
        public BatteryEnergy(float i_MaxHours) : base(i_MaxHours)
        {
        }

        public void Recharge(float i_Hours)
        {
            float hours = i_Hours;
            if (hours <= 0f || m_CurrentAmount + hours > r_MaxAmount)
            {
                throw new Exceptions.ValueRangeException("Charge hours out of range", 0f, r_MaxAmount - m_CurrentAmount);
            }

            m_CurrentAmount += hours;
        }
    }
}
