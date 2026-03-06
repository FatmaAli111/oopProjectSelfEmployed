using VehicleProjectOOP.Entities;

namespace VehicleProjectOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 0;
            while(i<3)
            {
                Console.WriteLine("Enter Id,Brand,Model,Year,MaxSpeed,fuelType,isAutomatic,numberOfDoors");

                int id = int.Parse(Console.ReadLine());
                string brand= Console.ReadLine();
                string model = Console.ReadLine();
                short year = short.Parse(Console.ReadLine());
                int maxspeed = int.Parse(Console.ReadLine());
                string fueltype = Console.ReadLine();
                bool isAutomatic = bool.Parse(Console.ReadLine());
                int numberOfDoors = int.Parse(Console.ReadLine());

                vehicle c = new car(id,brand,model,maxspeed,year,numberOfDoors,isAutomatic,fueltype);

                c.addVehicle();
                i++;
                
            }
            //Console.WriteLine(vehicle.vehicles.Length);
            for (int j = 0; j < vehicle.index; j++) { Console.WriteLine(vehicle.vehicles[j]);

                Console.WriteLine("----------------------------------------------------------------------");
            }
        }
    }
}
