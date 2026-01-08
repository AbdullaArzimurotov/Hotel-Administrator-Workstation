using System;
using System.Windows.Forms;

namespace HotelReservation
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Dastur Menu oynasidan boshlanadi
            Application.Run(new Menu());
        }
    }
}