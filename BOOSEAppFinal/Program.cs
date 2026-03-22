using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOOSEAppFinal
{
    internal static class Program
    {
        
        internal static void Run()
        {
            
        }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new BooseRunner());
        }
    }
}