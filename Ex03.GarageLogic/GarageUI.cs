using Ex03.GarageLogic.Energy;
using Ex03.GarageLogic.Enums;
using Ex03.GarageLogic.GarageSpace;
using Ex03.GarageLogic.Vehicles;
using Ex03.GarageLogic.Wheels;
using Ex03.GarageLogic;
using System;
using System.Collections.Generic;
using System.IO;

namespace Ex03.ConsoleUI
{
    public class GarageUI
    {
        private readonly Garage r_Garage;

        public GarageUI(Garage i_Garage)
        {
            r_Garage = i_Garage;
        }

        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                printMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            loadFromFile();
                            break;

                        case "2":
                            insertNewVehicle();
                            break;

                        case "3":
                            showLicensePlates();
                            break;

                        case "4":
                            changeStatus();
                            break;

                        case "5":
                            inflateToMax();
                            break;

                        case "6":
                            refuel();
                            break;

                        case "7":
                            recharge();
                            break;

                        case "8":
                            showFullVehicleData();
                            break;

                        case "0":
                            exit = true;
                            break;

                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine("Error: " + exception.Message);
                }

                Console.WriteLine();
            }
        }

        private void printMenu()
        {
            Console.WriteLine("=== Garage Management System ===");
            Console.WriteLine("1. Load vehicles from file");
            Console.WriteLine("2. Insert new i_vehicle (or mark existing as InRepair)");
            Console.WriteLine("3. Show license plates (optional status filter)");
            Console.WriteLine("4. Change i_vehicle status");
            Console.WriteLine("5. Inflate wheels to max");
            Console.WriteLine("6. Refuel i_vehicle");
            Console.WriteLine("7. Recharge electric i_vehicle");
            Console.WriteLine("8. Show full i_vehicle data");
            Console.WriteLine("0. Exit");
            Console.Write("Choose option: ");
        }

        private void loadFromFile()
        {
            Console.Write("Enter file name (default 'VehiclesDB.txt'): ");
            string fileName = Console.ReadLine();
            if (fileName == null || fileName.Length == 0)
            {
                fileName = "VehiclesDB.txt";
            }

            if (!File.Exists(fileName))
            {
                Console.WriteLine("File not found: " + fileName);
                return;
            }

            string[] allLines = File.ReadAllLines(fileName);
            int loadedCount = 0;

            for (int lineIndex = 0; lineIndex < allLines.Length; lineIndex++)
            {
                string currentLine = allLines[lineIndex];

                if (currentLine.Length > 0 && currentLine[0] == '*')
                {
                    break;
                }

                if (currentLine.Length > 0)
                {
                    bool inserted = tryInsertFromCsv(currentLine);
                    if (!inserted)
                    {
                        Console.WriteLine("Format error: Invalid record at line " + (lineIndex + 1));
                    }
                    else
                    {
                        loadedCount = loadedCount + 1;
                    }
                }
            }

            Console.WriteLine("Loaded " + loadedCount + " vehicles.");
        }

        private bool tryInsertFromCsv(string i_Line)
        {
            bool isSuccess = false;

            if (i_Line != null)
            {
                string[] fields = i_Line.Split(',');
                if (fields.Length >= 10)
                {
                    string vehicleType = fields[0];
                    string licensePlate = fields[1];
                    string modelName = fields[2];
                    float energyField = float.Parse(fields[3]);
                    string wheelManufacturer = fields[4];
                    float wheelPressure = float.Parse(fields[5]);
                    string ownerName = fields[6];
                    string ownerPhone = fields[7];

                    Vehicle vehicle = VehicleCreator.CreateVehicle(vehicleType, licensePlate, modelName);
                    if (vehicle != null)
                    {
                        if (vehicle.Energy != null)
                        {
                            float max = vehicle.Energy.MaxAmount;
                            float energyToSet = energyField > max ? (energyField / 100f) * max : energyField;
                            vehicle.Energy.SetAmount(energyToSet);
                        }

                        for (int i = 0; i < vehicle.Wheels.Count; i++)
                        {
                            Wheel oldWheel = vehicle.Wheels[i];
                            Wheel newWheel = new Wheel(wheelManufacturer, oldWheel.MaxAirPressure);
                            float target = wheelPressure > newWheel.MaxAirPressure ? newWheel.MaxAirPressure : wheelPressure;
                            float toAdd = target - newWheel.CurrentAirPressure;
                            if (toAdd > 0f)
                            {
                                newWheel.Inflate(toAdd);
                            }
                            vehicle.Wheels[i] = newWheel;
                        }

                        if (vehicle is Motorcycle)
                        {
                            Motorcycle motorcycle = (Motorcycle)vehicle;
                            motorcycle.LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), fields[8]);
                            motorcycle.EngineVolume = int.Parse(fields[9]);
                        }
                        else if (vehicle is Car)
                        {
                            Car car = (Car)vehicle;
                            car.Color = (eCarColor)Enum.Parse(typeof(eCarColor), fields[8]);
                            car.NumberOfDoors = int.Parse(fields[9]);
                        }
                        else if (vehicle is Truck)
                        {
                            Truck truck = (Truck)vehicle;
                            truck.HasCooledCargo = (fields[8] == "true" || fields[8] == "True");
                            truck.CargoVolume = float.Parse(fields[9]);
                        }

                        r_Garage.InsertOrMarkInRepair(vehicle, ownerName, ownerPhone);
                        isSuccess = true;
                    }
                }
            }

            return isSuccess;
        }

        private void insertNewVehicle()
        {
            Console.Write("License ID: ");
            string licensePlate = Console.ReadLine();
            if (licensePlate == null)
            {
                licensePlate = "";
            }

            if (r_Garage.Exists(licensePlate))
            {
                r_Garage.ChangeStatus(licensePlate, eVehicleStatus.InRepair);
                Console.WriteLine("Vehicle already exists. Status set to InRepair.");
                return;
            }

            Console.WriteLine("Supported types: FuelCar, ElectricCar, FuelMotorcycle, ElectricMotorcycle, Truck");

            Console.Write("Type: ");
            string vehicleType = Console.ReadLine();
            if (vehicleType == null)
            {
                vehicleType = "";
            }

            Console.Write("Model: ");
            string modelName = Console.ReadLine();
            if (modelName == null)
            {
                modelName = "";
            }

            Console.Write("Owner Name: ");
            string ownerName = Console.ReadLine();
            if (ownerName == null)
            {
                ownerName = "";
            }

            Console.Write("Owner Phone: ");
            string ownerPhone = Console.ReadLine();
            if (ownerPhone == null)
            {
                ownerPhone = "";
            }

            Vehicle vehicle = VehicleCreator.CreateVehicle(vehicleType, licensePlate, modelName);
            if (vehicle == null)
            {
                Console.WriteLine("Unsupported type");
                return;
            }

            fillVehicleDetails(vehicle);
            r_Garage.InsertOrMarkInRepair(vehicle, ownerName, ownerPhone);
            Console.WriteLine("Inserted");
        }

        private void fillVehicleDetails(Vehicle i_vehicle)
        {
            Console.Write("Wheel manufacturer: ");
            string wheelManufacturer = Console.ReadLine();
            if (wheelManufacturer == null)
            {
                wheelManufacturer = "";
            }

            Console.Write("Wheel air pressure (0-" + i_vehicle.Wheels[0].MaxAirPressure + "): ");
            string wheelPressureText = Console.ReadLine();
            float wheelPressure;
            bool isWheelPressureOk = float.TryParse(wheelPressureText, out wheelPressure);
            if (!isWheelPressureOk)
            {
                wheelPressure = 0f;
            }

            for (int index = 0; index < i_vehicle.Wheels.Count; index++)
            {
                Wheel oldWheel = i_vehicle.Wheels[index];
                Wheel newWheel = new Wheel(wheelManufacturer, oldWheel.MaxAirPressure);

                float targetPressure = wheelPressure;
                if (targetPressure < 0f)
                {
                    targetPressure = 0f;
                }
                if (targetPressure > newWheel.MaxAirPressure)
                {
                    targetPressure = newWheel.MaxAirPressure;
                }

                if (targetPressure > newWheel.CurrentAirPressure)
                {
                    float airToAdd = targetPressure - newWheel.CurrentAirPressure;
                    newWheel.Inflate(airToAdd);
                }

                i_vehicle.Wheels[index] = newWheel;
            }

            Console.Write("Energy level percent (0-100): ");
            string energyPercentText = Console.ReadLine();
            float energyPercent;
            bool isEnergyOk = float.TryParse(energyPercentText, out energyPercent);
            if (!isEnergyOk)
            {
                energyPercent = 0f;
            }

            float energyAmount = (energyPercent / 100f) * i_vehicle.Energy.MaxAmount;
            i_vehicle.Energy.SetAmount(energyAmount);

            if (i_vehicle is Motorcycle)
            {
                Motorcycle motorcycle = (Motorcycle)i_vehicle;

                Console.Write("License type (A/A1/AB/B1/A2/B2): ");
                string licenseTypeText = Console.ReadLine();
                if (licenseTypeText == null)
                {
                    licenseTypeText = "A";
                }
                motorcycle.LicenseType = (eLicenseType)Enum.Parse(typeof(eLicenseType), licenseTypeText);

                Console.Write("Engine volume (cc): ");
                string engineVolumeText = Console.ReadLine();
                int engineVolume;
                bool isEngineOk = int.TryParse(engineVolumeText, out engineVolume);
                if (!isEngineOk)
                {
                    engineVolume = 0;
                }
                motorcycle.EngineVolume = engineVolume;
            }
            else if (i_vehicle is Car)
            {
                Car car = (Car)i_vehicle;

                Console.Write("Color (Black/White/Silver/Red/Yellow): ");
                string colorText = Console.ReadLine();
                if (colorText == null)
                {
                    colorText = "Black";
                }
                car.Color = (eCarColor)Enum.Parse(typeof(eCarColor), colorText);

                Console.Write("Number of doors: ");
                string numberOfDoorsText = Console.ReadLine();
                int numberOfDoors;
                bool isDoorsOk = int.TryParse(numberOfDoorsText, out numberOfDoors);
                if (!isDoorsOk)
                {
                    numberOfDoors = 4;
                }
                car.NumberOfDoors = numberOfDoors;
            }
            else if (i_vehicle is Truck)
            {
                Truck truck = (Truck)i_vehicle;

                Console.Write("Cooled cargo? (true/false): ");
                string cooledText = Console.ReadLine();
                if (cooledText == null)
                {
                    cooledText = "false";
                }

                bool hasCooledCargo = false;
                if (cooledText == "true" || cooledText == "True")
                {
                    hasCooledCargo = true;
                }
                truck.HasCooledCargo = hasCooledCargo;

                Console.Write("Cargo volume: ");
                string cargoVolumeText = Console.ReadLine();
                float cargoVolume;
                bool isCargoOk = float.TryParse(cargoVolumeText, out cargoVolume);
                if (!isCargoOk)
                {
                    cargoVolume = 0f;
                }
                truck.CargoVolume = cargoVolume;
            }
        }
        
        private void showLicensePlates()
        {
            Console.Write("Filter by status (InRepair/Repaired/Paid or empty): ");
            string statusTextInput = Console.ReadLine();

            bool applyFilter = false;
            eVehicleStatus selectedStatus = eVehicleStatus.InRepair;

            if (statusTextInput != null && statusTextInput.Length > 0)
            {
                if (statusTextInput == "InRepair")
                {
                    selectedStatus = eVehicleStatus.InRepair;
                    applyFilter = true;
                }
                else if (statusTextInput == "Repaired")
                {
                    selectedStatus = eVehicleStatus.Repaired;
                    applyFilter = true;
                }
                else if (statusTextInput == "Paid")
                {
                    selectedStatus = eVehicleStatus.Paid;
                    applyFilter = true;
                }
                else
                {
                    Console.WriteLine("Unknown status. Showing all license plates.");
                }
            }

            List<string> licenseIds = applyFilter ? r_Garage.GetLicenseIds(selectedStatus) : r_Garage.GetLicenseIds(null);

            foreach (string licenseId in licenseIds)
            {
                Console.WriteLine(licenseId);
            }
        }

        private void changeStatus()
        {
            Console.Write("License ID: ");
            string licensePlate = Console.ReadLine();
            if (licensePlate == null)
            {
                licensePlate = "";
            }

            Console.Write("New status (InRepair/Repaired/Paid): ");
            string statusText = Console.ReadLine();
            if (statusText == null)
            {
                statusText = "";
            }

            eVehicleStatus newStatus = eVehicleStatus.InRepair;
            bool isValidStatus = false;

            if (statusText == "InRepair")
            {
                newStatus = eVehicleStatus.InRepair;
                isValidStatus = true;
            }
            else if (statusText == "Repaired")
            {
                newStatus = eVehicleStatus.Repaired;
                isValidStatus = true;
            }
            else if (statusText == "Paid")
            {
                newStatus = eVehicleStatus.Paid;
                isValidStatus = true;
            }

            if (!isValidStatus)
            {
                Console.WriteLine("Invalid status");
                return;
            }

            r_Garage.ChangeStatus(licensePlate, newStatus);
            Console.WriteLine("Updated");
        }

        private void inflateToMax()
        {
            Console.Write("License ID: ");
            string licensePlate = Console.ReadLine();
            if (licensePlate == null)
            {
                licensePlate = "";
            }

            r_Garage.InflateToMax(licensePlate);
            Console.WriteLine("Inflated all wheels to max");
        }

        private void refuel()
        {
            Console.Write("License ID: ");
            string licensePlate = Console.ReadLine();
            if (licensePlate == null)
            {
                licensePlate = "";
            }

            Console.Write("Fuel type (Octan95/Octan96/Octan98/Soler): ");
            string fuelTypeText = Console.ReadLine();
            if (fuelTypeText == null)
            {
                fuelTypeText = "";
            }

            Console.Write("Liters: ");
            string litersText = Console.ReadLine();
            float liters;
            bool isNumber = float.TryParse(litersText, out liters);
            if (!isNumber)
            {
                Console.WriteLine("Invalid number");
                return;
            }

            eFuelType fuelType = eFuelType.Octan95;
            bool isValidFuel = false;

            if (fuelTypeText == "Octan95")
            {
                fuelType = eFuelType.Octan95;
                isValidFuel = true;
            }
            else if (fuelTypeText == "Octan96")
            {
                fuelType = eFuelType.Octan96;
                isValidFuel = true;
            }
            else if (fuelTypeText == "Octan98")
            {
                fuelType = eFuelType.Octan98;
                isValidFuel = true;
            }
            else if (fuelTypeText == "Soler")
            {
                fuelType = eFuelType.Soler;
                isValidFuel = true;
            }

            if (!isValidFuel)
            {
                Console.WriteLine("Invalid fuel type");
                return;
            }

            r_Garage.Refuel(licensePlate, fuelType, liters);
            Console.WriteLine("Refueled");
        }

        private void recharge()
        {
            Console.Write("License ID: ");
            string licensePlate = Console.ReadLine();
            if (licensePlate == null)
            {
                licensePlate = "";
            }

            Console.Write("Hours: ");
            string hoursText = Console.ReadLine();
            float hours;
            bool isNumber = float.TryParse(hoursText, out hours);
            if (!isNumber)
            {
                Console.WriteLine("Invalid number");
                return;
            }

            r_Garage.Recharge(licensePlate, hours);
            Console.WriteLine("Recharged");
        }

        private void showFullVehicleData()
        {
            Console.Write("License ID: ");
            string licensePlate = Console.ReadLine();
            if (licensePlate == null)
            {
                licensePlate = "";
            }

            GarageVehicle garageVehicle = r_Garage.GetGarageVehicle(licensePlate);
            if (garageVehicle == null)
            {
                Console.WriteLine("Vehicle not found");
                return;
            }

            Vehicle vehicle = garageVehicle.Vehicle;
            
            Console.WriteLine("Type: " + GetVehicleTypeName(vehicle));
            Console.WriteLine("License: " + vehicle.LicenseId);
            Console.WriteLine("Model: " + vehicle.ModelName);
            Console.WriteLine("Owner Name: " + garageVehicle.OwnerName);
            Console.WriteLine("Owner Phone: " + garageVehicle.OwnerPhone);
            Console.WriteLine("Status: " + garageVehicle.Status);

            Console.WriteLine("Wheels: " + vehicle.Wheels.Count);
            for (int i = 0; i < vehicle.Wheels.Count; i++)
            {
                Wheel wheel = vehicle.Wheels[i];
                Console.WriteLine("  Wheel " + (i + 1) + ": Manufacturer: " + wheel.Manufacturer + ", Air Pressure: " + wheel.CurrentAirPressure);
            }

            Console.WriteLine("Energy Max: " + vehicle.Energy.MaxAmount);
            Console.WriteLine("Energy Current: " + vehicle.Energy.CurrentAmount);

            if (vehicle.Energy is FuelEnergy)
            {
                FuelEnergy fuelEnergy = (FuelEnergy)vehicle.Energy;
                Console.WriteLine("Fuel Type: " + fuelEnergy.FuelType);
            }
            else if (vehicle.Energy is BatteryEnergy)
            {
                BatteryEnergy batteryEnergy = (BatteryEnergy)vehicle.Energy;
                Console.WriteLine("Battery Level: " + vehicle.Energy.CurrentAmount + "/" + vehicle.Energy.MaxAmount);
            }

            if (vehicle is Motorcycle)
            {
                Motorcycle motorcycle = (Motorcycle)vehicle;
                Console.WriteLine("License Type: " + motorcycle.LicenseType);
                Console.WriteLine("Engine Volume: " + motorcycle.EngineVolume);
            }
            else if (vehicle is Car)
            {
                Car car = (Car)vehicle;
                Console.WriteLine("Color: " + car.Color);
                Console.WriteLine("Number of Doors: " + car.NumberOfDoors);
            }
            else if (vehicle is Truck)
            {
                Truck truck = (Truck)vehicle;
                string cooledText = "false";
                if (truck.HasCooledCargo)
                {
                    cooledText = "true";
                }
                Console.WriteLine("Cooled Cargo: " + cooledText);
                Console.WriteLine("Cargo Volume: " + truck.CargoVolume);
            }
        }

        private string GetVehicleTypeName(Vehicle i_Vehicle)
        {
            string typeName = "Unknown";

            if (i_Vehicle is ElectricCar)
            {
                typeName = "Electric Car";
            }
            else if (i_Vehicle is FuelCar)
            {
                typeName = "Fuel Car";
            }
            else if (i_Vehicle is ElectricMotorcycle)
            {
                typeName = "Electric Motorcycle";
            }
            else if (i_Vehicle is FuelMotorcycle)
            {
                typeName = "Fuel Motorcycle";
            }
            else if (i_Vehicle is Truck)
            {
                typeName = "Truck";
            }

            return typeName;
        }
    }
}
