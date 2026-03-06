using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleProjectOOP.Entities
{
    class truck:vehicle
    {
        public decimal loadCapacity { get; set; }
        public bool tailerAttached { get; set; }
        public override void addVehicle()
        {
            vehicle.vehicles[vehicle.index] =this;
            vehicle.index++;
        }

    }
}
