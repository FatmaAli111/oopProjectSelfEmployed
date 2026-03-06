using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleProjectOOP.Entities
{
    class car:vehicle
    {
        public int numberOfDoors { get; set; }
        public bool isAutomatic { get; set; }
        public string fuelType { get; set; }
        public car(int id,string brand,string model,int maxSpeed, short year,
            int numberOfDoors, bool isAutomatic, string fuelType) :base(id,brand,model,maxSpeed,year)
        {
            this.numberOfDoors = numberOfDoors;
            this.isAutomatic = isAutomatic;
            this.fuelType = fuelType;
        }
        public override void addVehicle()
        {
            vehicle.vehicles[vehicle.index] = this;
            vehicle.index++;
        }
        public override string ToString()
        {
            return $"ID:{id}\nBrand:{brand}\nModel:{model}\nMaxSpeed:{maxSpeed}\nYearOfRelease:{year}\n"
            + $"numberOfDoors:{numberOfDoors}\nisAutomatic:{isAutomatic}\nfuelType:{fuelType}";
        }
    }
}
