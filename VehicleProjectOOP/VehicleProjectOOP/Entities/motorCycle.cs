using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleProjectOOP.Entities
{
    class motorCycle : vehicle
    {
        public decimal engineCapacity { get; set; }
        public string type { get; set; }

        public override void addVehicle()
        {
            vehicle.vehicles[vehicle.index] = this;
            vehicle.index++;
        }


    }
}
