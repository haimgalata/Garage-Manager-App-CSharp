namespace Ex03.GarageLogic.Wheels
{
    public class Wheel
    {
        private readonly string r_Manufacturer;
        private readonly float r_MaxAirPressure;
        private float m_CurrentAirPressure;

        public Wheel(string i_Manufacturer, float i_MaxAirPressure)
        {
            r_Manufacturer = i_Manufacturer;
            r_MaxAirPressure = i_MaxAirPressure;
            m_CurrentAirPressure = 0f;
        }

        public string Manufacturer
        {
            get 
            {
                return r_Manufacturer;
            }
        }

        public float MaxAirPressure
        {
            get
            {
                return r_MaxAirPressure; 
            }
        }

        public float CurrentAirPressure
        {
            get
            {
                return m_CurrentAirPressure;
            }
        }

        public void Inflate(float i_AirToAdd)
        {
            float amount = i_AirToAdd;
            if (amount <= 0f || m_CurrentAirPressure + amount > r_MaxAirPressure)
            {
                throw new Exceptions.ValueRangeException("Air pressure out of range", 0f, r_MaxAirPressure - m_CurrentAirPressure);
            }

            m_CurrentAirPressure += amount;
        }

        public void InflateToMax()
        {
            m_CurrentAirPressure = r_MaxAirPressure;
        }
    }
}
