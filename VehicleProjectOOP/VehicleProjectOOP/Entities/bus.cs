using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleProjectOOP.Entities
{
    class bus:vehicle
    {
        public int passengerCapacity { get; set; }
        public bool hasAirConditioning { get; set; }
        public int numberOfDoors { get; set; }

        public override void addVehicle()
        {
            vehicle.vehicles[vehicle.index] = this;
            vehicle.index++;
        }

    }
}
