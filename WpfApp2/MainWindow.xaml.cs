using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private readonly List<User> _users = new()
        {
            new Client(1, "client", "123", "Иванов Иван Иванович", "ivanov@mail.ru", 1001),
            new Client(2, "client2", "123", "Петрова Анна Сергеевна", "petrova@mail.ru", 1002),
            new Employee(3, "sotrudnik", "123", "Сидоров Пётр Алексеевич", "sidorov@lib.ru", "Библиотекарь", new Department(1, "Отдел художественной литературы")),
            new Admin(4, "admin", "123", "Администратор Системы", "admin@lib.ru")
        };

        private User _currentUser;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            var user = _users.FirstOrDefault(u => u.Authenticate(LoginBox.Text.Trim(), PasswordBox.Password));

            if (user == null)
            {
                ErrorText.Text = "Неверный логин или пароль";
                return;
            }

            _currentUser = user;
            ShowMainPanel(user);
        }

        private void ShowMainPanel(User user)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Visible;
            WelcomeText.Text = user.GetWelcomeMessage();

            if (user is Client)
            {
                ClientBookList.Visibility = Visibility.Visible;
                EmployeeBookGrid.Visibility = Visibility.Collapsed;
                ManageBtn.Visibility = Visibility.Collapsed;
            }
            else if (user is Employee || user is Admin)
            {
                EmployeeBookGrid.Visibility = Visibility.Visible;
                ClientBookList.Visibility = Visibility.Collapsed;
                ManageBtn.Visibility = Visibility.Visible;
            }

            UpdateView();
        }

        private void UpdateView()
        {
            if (_currentUser is Client)
            {
                ClientBookList.ItemsSource = BookRepository.Books
                    .Select(b => $"{b.Title} - {b.Author} ({b.Year}) | жанр: {b.Genre} | в наличии: {b.AvailableCount}");
            }
            else
            {
                EmployeeBookGrid.ItemsSource = BookRepository.Books;
            }
            CountText.Text = $"Всего книг в каталоге: {BookRepository.Books.Count}";
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateView();
            MessageBox.Show("Список книг успешно обновлен!", "Обновление");
        }

        private void ManageBtn_Click(object sender, RoutedEventArgs e)
        {
            var manageWindow = new ManageBooksWindow();
            manageWindow.Owner = this;
            manageWindow.ShowDialog();
            UpdateView();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _currentUser = null;
            LoginBox.Clear();
            PasswordBox.Clear();
            ErrorText.Text = "";
            ClientBookList.ItemsSource = null;
            EmployeeBookGrid.ItemsSource = null;
            ManageBtn.Visibility = Visibility.Collapsed;
            MainPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }
    }
}