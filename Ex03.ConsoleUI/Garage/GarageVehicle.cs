using Ex03.GarageLogic.Enums;
using Ex03.GarageLogic.Vehicles;

namespace Ex03.GarageLogic.GarageSpace
{
    public class GarageVehicle
    {
        private readonly Vehicle r_Vehicle;
        private eVehicleStatus m_Status;
        private readonly string r_OwnerName;
        private readonly string r_OwnerPhone;

        public GarageVehicle(Vehicle i_Vehicle, string i_OwnerName, string i_OwnerPhone)
        {
            r_Vehicle = i_Vehicle;
            r_OwnerName = i_OwnerName;
            r_OwnerPhone = i_OwnerPhone;
            m_Status = eVehicleStatus.InRepair;
        }

        public Vehicle Vehicle
        {
            get 
            {
                return r_Vehicle;
            }
        }

        public string OwnerName
        {
            get
            {
                return r_OwnerName; 
            }
        }

        public string OwnerPhone
        {
            get
            {
                return r_OwnerPhone; 
            }
        }

        public eVehicleStatus Status
        {
            get
            {
                return m_Status; 
            }
        }

        public void SetStatus(eVehicleStatus i_Status)
        {
            m_Status = i_Status;
        }
    }
}
