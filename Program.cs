using System;
using System.Windows.Forms;

namespace MaintenanceTracker.WinForms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Console.WriteLine("About to create database....");
        using (var db = new MaintenanceContext())
            db.Database.EnsureCreated();
        Console.WriteLine("Database create attempt finished.");

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}