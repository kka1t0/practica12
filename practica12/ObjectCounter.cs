using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica12
{
    internal class ObjectCounter
    {
        private static int ObjCount;

        public ObjectCounter()
        {
            ObjCount++;
        }

        public static void Count()
        {
            Console.WriteLine($"Количество созданных объектов: {ObjCount}");
        }
    }
}
