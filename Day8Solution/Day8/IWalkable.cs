using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8
{
    internal interface IWalkable
    {
        void Walk();
    }
    class Robot : IWalkable
    {
        void IWalkable.Walk()
        {
            Console.WriteLine("Walking");
        }
    }
}
