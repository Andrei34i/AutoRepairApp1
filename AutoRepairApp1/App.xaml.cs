using System.Windows;
using AutoRepairApp1.DataAccess; // Пространство имён проекта.AutoRepairApp1.DataAccess

namespace AutoRepairApp1 // Пространство имён проекта
{
    public partial class App : Application
    {
        public static AppDbContext DbContext { get; private set; }
        public static DataService DataService { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DbContext = new AppDbContext();
            DataService = new DataService(DbContext);
        }
    }
}