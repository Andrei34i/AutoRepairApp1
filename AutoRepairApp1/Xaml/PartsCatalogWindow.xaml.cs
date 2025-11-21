using AutoRepairApp1.DataAccess; // Пространство имён проекта.AutoRepairApp.DataAccess
using AutoRepairApp1.Models;     // Пространство имён проекта.AutoRepairApp.Models
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AutoRepairApp1.Xaml // Пространство имён проекта.AutoRepairApp.Xaml
{
    public partial class PartsCatalogWindow : Window
    {
        private List<Part> allParts = new List<Part>();
        private List<Category> allCategories = new List<Category>();

        public PartsCatalogWindow()
        {
            InitializeComponent();
            LoadCategories();
            LoadParts();
        }

        private void LoadCategories()
        {
            allCategories.Clear();
            allCategories = App.DataService.GetCategories(); // Теперь App.DataService доступен
            allCategories.Insert(0, new Category { CategoryId = -1, Name = "Все категории" });
            CategoryFilterComboBox.ItemsSource = allCategories;
            CategoryFilterComboBox.DisplayMemberPath = "Name";
            CategoryFilterComboBox.SelectedIndex = 0;
        }

        private void LoadParts()
        {
            allParts.Clear();
            allParts = App.DataService.GetParts(); // Теперь App.DataService доступен
            PartsDataGrid.ItemsSource = allParts;
        }

        private void FilterParts()
        {
            var selectedCategory = CategoryFilterComboBox.SelectedItem as Category;
            string searchTerm = SearchTextBox.Text?.ToLower() ?? "";

            var filteredParts = allParts.AsEnumerable();

            if (selectedCategory != null && selectedCategory.CategoryId != -1)
            {
                filteredParts = filteredParts.Where(p => p.CategoryId == selectedCategory.CategoryId);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filteredParts = filteredParts.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Article.ToLower().Contains(searchTerm) ||
                    (p.Manufacturer?.ToLower().Contains(searchTerm) ?? false));
            }

            PartsDataGrid.ItemsSource = filteredParts.ToList();
        }

        private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterParts();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterParts();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadParts();
            FilterParts();
        }
    }
}