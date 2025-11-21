// XAML/LoginWindow.xaml.cs
using System.Windows;
using AutoRepairApp1.Models; // Для модели Client
using AutoRepairApp1.DataAccess; // Для DataService

namespace AutoRepairApp1.Xaml
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text?.Trim();
            string phone = PhoneTextBox.Text?.Trim();
            string email = EmailTextBox.Text?.Trim();

            // Проверка на заполненность полей
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email))
            {
                ErrorMessageTextBlock.Text = "Пожалуйста, заполните все поля (ФИО, Телефон, Email).";
                ErrorMessageTextBlock.Visibility = Visibility.Visible;
                return;
            }

            // Проверка существования клиента в базе данных
            var client = App.DataService.GetClientByDetails(fullName, phone, email);

            if (client != null)
            {
                // Клиент найден, можно открыть главное окно
                // Можно передать информацию о клиенте в главное окно, если нужно
                MainWindow mainWindow = new MainWindow(); // Или передайте client, если нужно
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Клиент не найден, можно предложить регистрацию или вывести ошибку
                ErrorMessageTextBlock.Text = "Клиент с указанными данными не найден. Пожалуйста, проверьте введенные данные или зарегистрируйтесь.";
                ErrorMessageTextBlock.Visibility = Visibility.Visible;
            }
        }
    }
}