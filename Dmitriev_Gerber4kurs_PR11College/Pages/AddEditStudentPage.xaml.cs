using Dmitriev_Gerber4kurs_PR11College.Model;
using Dmitriev_Gerber4kurs_PR11College.Services;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_PR11College.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditStudentPage.xaml
    /// </summary>
    public partial class AddEditStudentPage : Page
    {
        private Dmitriev_Gerber_PR11CollegeEntities _context;
        private Student _currentStudent = new Student();

        public AddEditStudentPage(Student selectedStudent)
        {
            InitializeComponent();

            _context = DBHelper.GetContext();

            if (selectedStudent != null)
                _currentStudent = selectedStudent;

            if (_currentStudent.StudentId == 0)
            {
                _currentStudent.DateOfBirth = DateTime.Today.AddYears(-16);
                _currentStudent.Status = "Обучается";
            }

            DataContext = _currentStudent;
            CmbGroup.ItemsSource = _context.StudyGroup.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentStudent.LastName)) errors.AppendLine("Укажите фамилию");
            if (string.IsNullOrWhiteSpace(_currentStudent.FirstName)) errors.AppendLine("Укажите имя");
            if (_currentStudent.StudyGroup == null) errors.AppendLine("Выберите группу");
            if (string.IsNullOrWhiteSpace(_currentStudent.FormOfStudy)) errors.AppendLine("Выберите форму обучения");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_currentStudent.StudentId == 0)
            {
                _context.Student.Add(_currentStudent);
            }

            try
            {
                _context.SaveChanges();
                MessageBox.Show("Информация сохранена!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
