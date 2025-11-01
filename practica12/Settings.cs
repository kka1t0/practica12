using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica12
{
    internal class Settings
    {
        private static readonly string Path;

        static Settings()
        {
            Path = "C:\\Users\\kaito\\source\\repos\\practica12\\practica12\\ProgramConfig.cs";
        }
        public static void FilePath()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {Path}");
        }
    }
}
