using AutoRepairApp1.DataAccess; // Пространство имён проекта.AutoRepairApp.DataAccess
using AutoRepairApp1.Models;     // Пространство имён проекта.AutoRepairApp.Models
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AutoRepairApp1.Xaml // Пространство имён проекта.AutoRepairApp.Xaml
{
    public partial class CreateOrderWindow : Window
    {
        private Car selectedCar;
        private List<Part> allParts = new List<Part>();
        private List<Work> allWorks = new List<Work>();
        private List<OrderItem> orderItems = new List<OrderItem>();

        public CreateOrderWindow()
        {
            InitializeComponent();
            LoadPartsAndWorks();
        }

        private void LoadPartsAndWorks()
        {
            allParts.Clear();
            allParts = App.DataService.GetParts(); // Теперь App.DataService доступен
            PartsComboBox.ItemsSource = allParts;
            PartsComboBox.DisplayMemberPath = "Name";

            allWorks.Clear();
            allWorks = App.DataService.GetWorks(); // Теперь App.DataService доступен
            WorksComboBox.ItemsSource = allWorks;
            WorksComboBox.DisplayMemberPath = "Name";
        }

        private void FindCarButton_Click(object sender, RoutedEventArgs e)
        {
            string input = VinOrLicenseTextBox.Text?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Пожалуйста, введите VIN или гос. номер.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            selectedCar = App.DataService.GetCarByVIN(input); // Теперь App.DataService доступен
            if (selectedCar == null)
            {
                selectedCar = App.DataService.GetCarByLicensePlate(input); // Теперь App.DataService доступен
            }

            if (selectedCar != null)
            {
                var client = App.DataService.GetClients().FirstOrDefault(c => c.ClientId == selectedCar.ClientId); // Теперь App.DataService доступен
                CarInfoTextBlock.Text = $"VIN: {selectedCar.VIN}\nМарка: {selectedCar.Brand}\nМодель: {selectedCar.Model}\nГос. номер: {selectedCar.LicensePlate}\nКлиент: {client?.FullName ?? "N/A"}";
            }
            else
            {
                selectedCar = null;
                CarInfoTextBlock.Text = "Автомобиль не найден.";
                MessageBox.Show("Автомобиль с указанным VIN или гос. номером не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AddPartButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCar == null)
            {
                MessageBox.Show("Сначала найдите автомобиль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedPart = PartsComboBox.SelectedItem as Part;
            if (selectedPart == null)
            {
                MessageBox.Show("Пожалуйста, выберите запчасть.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (quantity > selectedPart.StockQty)
            {
                MessageBox.Show($"Недостаточно запчастей '{selectedPart.Name}' на складе. Доступно: {selectedPart.StockQty}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            orderItems.Add(new OrderItem
            {
                Type = "Запчасть",
                ItemId = selectedPart.PartId,
                Name = selectedPart.Name,
                Price = selectedPart.Price,
                Quantity = quantity,
                Total = selectedPart.Price * quantity
            });

            RefreshOrderItemsGrid();
        }

        private void AddWorkButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCar == null)
            {
                MessageBox.Show("Сначала найдите автомобиль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedWork = WorksComboBox.SelectedItem as Work;
            if (selectedWork == null)
            {
                MessageBox.Show("Пожалуйста, выберите работу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            orderItems.Add(new OrderItem
            {
                Type = "Работа",
                ItemId = selectedWork.WorkId,
                Name = selectedWork.Name,
                Price = selectedWork.Price,
                Quantity = 1,
                Total = selectedWork.Price
            });

            RefreshOrderItemsGrid();
        }

        private void RefreshOrderItemsGrid()
        {
            OrderItemsDataGrid.ItemsSource = null;
            OrderItemsDataGrid.ItemsSource = orderItems;
            UpdateTotalAmount();
        }

        private void UpdateTotalAmount()
        {
            decimal total = orderItems.Sum(item => item.Total);
            TotalAmountTextBlock.Text = total.ToString("C");
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.DataContext as OrderItem;

            if (item != null)
            {
                orderItems.Remove(item);
                RefreshOrderItemsGrid();
            }
        }

        private void CreateOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedCar == null)
            {
                MessageBox.Show("Сначала найдите автомобиль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!orderItems.Any())
            {
                MessageBox.Show("Добавьте хотя бы одну запчасть или работу.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal totalAmount = orderItems.Sum(item => item.Total);

            var order = new Order
            {
                CarId = selectedCar.CarId,
                OrderDate = DateTime.Now,
                Status = "Новый",
                TotalAmount = totalAmount,
                OrderParts = orderItems.Where(i => i.Type == "Запчасть").Select(oi => new OrderPart
                {
                    PartId = oi.ItemId,
                    Quantity = oi.Quantity
                }).ToList(),
                OrderWorks = orderItems.Where(i => i.Type == "Работа").Select(oi => new OrderWork
                {
                    WorkId = oi.ItemId
                }).ToList()
            };

            try
            {
                App.DataService.AddOrder(order); // Теперь App.DataService доступен
                MessageBox.Show("Заказ-наряд успешно создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class OrderItem
    {
        public string Type { get; set; }
        public int ItemId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}