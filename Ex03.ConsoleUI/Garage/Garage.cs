using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Enums;
using Ex03.GarageLogic.Vehicles;
using System.Collections.Generic;
using System;

namespace Ex03.GarageLogic.GarageSpace
{
    public class Garage
    {
        private readonly Dictionary<string, GarageVehicle> r_Vehicles;

        public Garage()
        {
            r_Vehicles = new Dictionary<string, GarageVehicle>();
        }

        public bool Exists(string i_LicenseId)
        {
            return r_Vehicles.ContainsKey(i_LicenseId);
        }

        public void InsertOrMarkInRepair(Vehicle i_Vehicle, string i_OwnerName, string i_OwnerPhone)
        {
            if (Exists(i_Vehicle.LicenseId))
            {
                r_Vehicles[i_Vehicle.LicenseId].SetStatus(eVehicleStatus.InRepair);
            }
            else
            {
                GarageVehicle garageVehicle = new GarageVehicle(i_Vehicle, i_OwnerName, i_OwnerPhone);
                r_Vehicles.Add(i_Vehicle.LicenseId, garageVehicle);
            }
        }

        public List<string> GetLicenseIds(eVehicleStatus? i_Filter)
        {
            List<string> licenseIds = new List<string>();

            foreach (KeyValuePair<string, GarageVehicle> licenseEntry in r_Vehicles)
            {
                if (!i_Filter.HasValue || licenseEntry.Value.Status == i_Filter.Value)
                {
                    licenseIds.Add(licenseEntry.Key);
                }
            }

            return licenseIds;
        }

        public void ChangeStatus(string i_LicenseId, eVehicleStatus i_Status)
        {
            if (!Exists(i_LicenseId))
            {
                throw new ArgumentException("License not found: " + i_LicenseId);
            }

            r_Vehicles[i_LicenseId].SetStatus(i_Status);
        }

        public void InflateToMax(string i_LicenseId)
        {
            if (!Exists(i_LicenseId))
            {
                throw new ArgumentException("License not found: " + i_LicenseId);
            }

            r_Vehicles[i_LicenseId].Vehicle.InflateAllToMax();
        }

        public void Refuel(string i_LicenseId, eFuelType i_FuelType, float i_Liters)
        {
            if (!Exists(i_LicenseId))
            {
                throw new ArgumentException("License not found: " + i_LicenseId);
            }

            Vehicle vehicle = r_Vehicles[i_LicenseId].Vehicle;
            FuelEnergy fuelEnergy = vehicle.Energy as FuelEnergy;
            if (fuelEnergy == null)
            {
                throw new ArgumentException("Vehicle is not fuel-based");
            }

            fuelEnergy.Refuel(i_Liters, i_FuelType);
        }

        public void Recharge(string i_LicenseId, float i_Hours)
        {
            if (!Exists(i_LicenseId))
            {
                throw new ArgumentException("License not found: " + i_LicenseId);
            }

            Vehicle vehicle = r_Vehicles[i_LicenseId].Vehicle;
            BatteryEnergy batteryEnergy = vehicle.Energy as BatteryEnergy;
            if (batteryEnergy == null)
            {
                throw new ArgumentException("Vehicle is not electric");
            }

            batteryEnergy.Recharge(i_Hours);
        }

        public Vehicle GetVehicle(string i_LicenseId)
        {
            if (!Exists(i_LicenseId))
            {
                throw new ArgumentException("License not found: " + i_LicenseId);
            }

            return r_Vehicles[i_LicenseId].Vehicle;
        }

        public GarageVehicle GetGarageVehicle(string i_LicenseId)
        {
            if (!Exists(i_LicenseId))
            {
                throw new ArgumentException("License not found: " + i_LicenseId);
            }

            return r_Vehicles[i_LicenseId];
        }
    }
}
