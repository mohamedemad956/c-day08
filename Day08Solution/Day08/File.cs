using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08
{
    internal class File : IReadable, IWritable
    {
        public void Read()
        {
            Console.WriteLine("Read File");
        }

        public void Write()
        {
            Console.WriteLine("Write File");
        }
    }
}
