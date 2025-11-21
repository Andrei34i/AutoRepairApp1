using AutoRepairApp1.DataAccess;
using AutoRepairApp1.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AutoRepairApp1.Xaml // Пространство имён проекта.AutoRepairApp.Xaml
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PartsCatalogButton_Click(object sender, RoutedEventArgs e)
        {
            PartsCatalogWindow partsWindow = new PartsCatalogWindow();
            partsWindow.Show();
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            CreateOrderWindow orderWindow = new CreateOrderWindow();
            orderWindow.Show();
        }

        private void OrderHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            OrderHistoryWindow historyWindow = new OrderHistoryWindow();
            historyWindow.Show();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}
