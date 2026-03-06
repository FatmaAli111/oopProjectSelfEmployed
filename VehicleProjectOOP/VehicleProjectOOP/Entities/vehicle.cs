using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleProjectOOP.Entities
{
    abstract class vehicle
    {
        public int id { get; set; }
        public string brand { get; set; }
        public string model { get; set; }
        public decimal maxSpeed { get; set; }
        public short year { get; set; }
        public static vehicle[] vehicles=new vehicle[1000];
        public static int index;
        protected vehicle(int id, string brand, string model, int maxSpeed, short year)
        {
            this.id = id;
            this.brand = brand;
            this.model = model;
            this.maxSpeed = maxSpeed;
            this.year = year;
        }
        protected vehicle()
        {
        }
        public abstract void addVehicle();

        public override string ToString()
        {
            return $"ID:{id}\nBrand:{brand}\nModel:{model}\nMaxSpeed:{maxSpeed}\nYearOfRelease:{year}\n";
        }

    }
}
