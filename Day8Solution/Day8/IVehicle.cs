using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8
{
    internal interface IVehicle
    {
        public void StartEngine();
        public void StopEngine();


    }
    class Car:IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Start for Car");
        }
        public void StopEngine()
        {
            Console.WriteLine("Stop For Car");
        }

    }
    class Bike:IVehicle
    {
        public void StartEngine()
        {
            Console.WriteLine("Start for Bike");
        }
        public void StopEngine()
        {
            Console.WriteLine("Stop For Bike");
        }
    }
}
