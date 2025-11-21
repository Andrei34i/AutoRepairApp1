using AutoRepairApp1.DataAccess; // Пространство имён проекта.AutoRepairApp.DataAccess
using AutoRepairApp1.Models;     // Пространство имён проекта.AutoRepairApp.Models
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AutoRepairApp1.Xaml // Пространство имён проекта.AutoRepairApp.Xaml
{
    public partial class OrderHistoryWindow : Window
    {
        private List<Order> allOrders = new List<Order>();

        public OrderHistoryWindow()
        {
            InitializeComponent();
            LoadOrderHistory();
        }

        private void LoadOrderHistory()
        {
            allOrders.Clear();
            allOrders = App.DataService.GetOrders(); // Теперь App.DataService доступен
            OrdersDataGrid.ItemsSource = allOrders;
        }

        private void ViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var order = button?.DataContext as Order;

            if (order != null)
            {
                string details = $"Заказ #{order.OrderId}\n";
                details += $"Клиент: {order.Client.FullName}\n";
                details += $"VIN: {order.Car.VIN}\n";
                details += $"Дата: {order.OrderDate:dd.MM.yyyy HH:mm}\n";
                details += $"Статус: {order.Status}\n";
                details += $"Итого: {order.TotalAmount:C}\n\n";

                details += "Запчасти:\n";
                foreach (var op in order.OrderParts)
                {
                    details += $"- {op.Part.Name}: {op.Quantity} x {op.Part.Price:C} = {(op.Quantity * op.Part.Price):C}\n";
                }

                details += "\nРаботы:\n";
                foreach (var ow in order.OrderWorks)
                {
                    details += $"- {ow.Work.Name}: {ow.Work.Price:C}\n";
                }

                MessageBox.Show(details, $"Детали заказа #{order.OrderId}");
            }
        }
    }
}