using System.Collections.Generic;
using System.Collections.Generic;
using System.Text;
using System.Text;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Shapes;
using WpfApp3;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private List<User> users = new List<User>();
        private User? currentUser;
        private Book? editingBook;

        public MainWindow()
        {
            InitializeComponent();
            InitializeUsers();
            BookStorage.LoadFromFile();
        }

        private void InitializeUsers()
        {
            users = new List<User>
            {
                new Client { Login = "pacan", Password = "1337228", Name = "Серков Данил (Читатель и олимпиадник)", CardNumber = "CH-7741" },
                new Employee {
                    Login = "admin",
                    Password = "123123",
                    Name = "Эмиль Шакуров (библиотекарь)",
                    Position = "Старший администратор",
                    WorkDepartment = new Department { Title = "абонемент литературы" }
                }
            };
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredLogin = LoginTextBox.Text;
            string enteredPassword = PasswordBox.Password;

            User? foundUser = users.Find(u => u.Login == enteredLogin && u.Password == enteredPassword);

            if (foundUser != null)
            {
                ErrorTextBlock.Text = "";
                currentUser = foundUser;
                ShowDashboard(foundUser);
            }
            else
            {
                ErrorTextBlock.Text = "Неверный логин или пароль";
            }
        }

        private void ShowDashboard(User user)
        {
            AuthPanel.Visibility = Visibility.Collapsed;
            ContentPanel.Visibility = Visibility.Visible;
            BookEditorView.Visibility = Visibility.Collapsed;

            WelcomeTextBlock.Text = $"Добро пожаловать, {user.Name}!";

            if (user is Client)
            {
                ClientView.Visibility = Visibility.Visible;
                EmployeeView.Visibility = Visibility.Collapsed;
                LoadClientBooks();
            }
            else if (user is Employee employee)
            {
                EmployeeView.Visibility = Visibility.Visible;
                ClientView.Visibility = Visibility.Collapsed;

                WelcomeTextBlock.Text += $" [{employee.WorkDepartment.Title}]";
                EmployeeBookGrid.ItemsSource = BookStorage.Books;
                EmployeeBookGrid.Items.Refresh();
            }
        }

        private void RefreshClientBooks_Click(object sender, RoutedEventArgs e)
        {
            BookStorage.LoadFromFile();
            LoadClientBooks();
        }

        private void LoadClientBooks()
        {
            ClientBookGrid.ItemsSource = null;
            ClientBookGrid.ItemsSource = BookStorage.Books;
        }

        private void OpenAddBook_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser is not Employee) return;

            editingBook = null;
            EditorTitleTextBlock.Text = "Добавление новой книги";
            EditorErrorTextBlock.Text = "";

            BookTitleTextBox.Text = "";
            BookAuthorTextBox.Text = "";
            BookYearTextBox.Text = "";
            BookIsbnTextBox.Text = "";

            EmployeeView.Visibility = Visibility.Collapsed;
            BookEditorView.Visibility = Visibility.Visible;
        }

        private void OpenEditBook_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser is not Employee) return;

            if (EmployeeBookGrid.SelectedItem is not Book selectedBook)
            {
                MessageBox.Show("Выберите книгу в таблице для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            editingBook = selectedBook;
            EditorTitleTextBlock.Text = "Редактирование книги";
            EditorErrorTextBlock.Text = "";

            BookTitleTextBox.Text = selectedBook.Title;
            BookAuthorTextBox.Text = selectedBook.Author;
            BookYearTextBox.Text = selectedBook.Year.ToString();
            BookIsbnTextBox.Text = selectedBook.ISBN;

            EmployeeView.Visibility = Visibility.Collapsed;
            BookEditorView.Visibility = Visibility.Visible;
        }

        private void SaveBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser is not Employee) return;

            string title = BookTitleTextBox.Text.Trim();
            string author = BookAuthorTextBox.Text.Trim();
            string isbn = BookIsbnTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(isbn))
            {
                EditorErrorTextBlock.Text = "Заполните все текстовые поля!";
                return;
            }

            if (title.Contains('|') || author.Contains('|') || isbn.Contains('|'))
            {
                EditorErrorTextBlock.Text = "Символ '|' запрещен для ввода!";
                return;
            }

            if (!int.TryParse(BookYearTextBox.Text.Trim(), out int year) || year < 1000 || year > 2100)
            {
                EditorErrorTextBlock.Text = "Введите корректный год издания (число от 1000 до 2100).";
                return;
            }

            if (editingBook == null)
            {
                Book newBook = new Book
                {
                    Title = title,
                    Author = author,
                    Year = year,
                    ISBN = isbn
                };
                BookStorage.AddBook(newBook);
            }
            else
            {
                BookStorage.UpdateBook(editingBook, title, author, year, isbn);
            }

            ReturnToEmployeeGrid();
        }

        private void CancelEditorButton_Click(object sender, RoutedEventArgs e)
        {
            ReturnToEmployeeGrid();
        }

        private void ReturnToEmployeeGrid()
        {
            BookEditorView.Visibility = Visibility.Collapsed;
            EmployeeView.Visibility = Visibility.Visible;
            EmployeeBookGrid.ItemsSource = BookStorage.Books;
            EmployeeBookGrid.Items.Refresh();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            currentUser = null;
            editingBook = null;
            ContentPanel.Visibility = Visibility.Collapsed;
            BookEditorView.Visibility = Visibility.Collapsed;
            AuthPanel.Visibility = Visibility.Visible;
            LoginTextBox.Text = "";
            PasswordBox.Clear();
        }
    }
}
