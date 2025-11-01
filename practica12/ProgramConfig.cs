using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica12
{
    internal class ProgramConfig
    {
        private const string ProgramVersion = "1.0.0";
        private const string ProgramDeveloperName = "Егор";

        public static void Info()
        {
            Console.WriteLine($"Версия программы: {ProgramVersion}\nРазработчик программы: {ProgramDeveloperName}");
        }
    }
}
