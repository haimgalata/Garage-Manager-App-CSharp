namespace Ex03.GarageLogic.Energy
{
    public abstract class EnergySource
    {
        protected readonly float r_MaxAmount;
        protected float m_CurrentAmount;

        protected EnergySource(float i_MaxAmount)
        {
            r_MaxAmount = i_MaxAmount;
            m_CurrentAmount = 0f;
        }

        public float MaxAmount
        {
            get 
            {
                return r_MaxAmount;
            }
        }

        public float CurrentAmount
        {
            get
            {
                return m_CurrentAmount;
            }
        }

        public float RemainingFraction
        {
            get
            {
                return r_MaxAmount == 0f ? 0f : m_CurrentAmount / r_MaxAmount;
            }
        }

        public void SetAmount(float i_Amount)
        {
            float amount = i_Amount;
            if (amount < 0f || amount > r_MaxAmount)
            {
                throw new Exceptions.ValueRangeException("Energy amount out of range", 0f, r_MaxAmount);
            }

            m_CurrentAmount = amount;
        }
    }
}
