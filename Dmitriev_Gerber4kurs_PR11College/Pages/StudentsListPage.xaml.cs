using Dmitriev_Gerber4kurs_PR11College.Model;
using Dmitriev_Gerber4kurs_PR11College.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_PR11College.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentsListPage.xaml
    /// </summary>
    public partial class StudentsListPage : Page
    {
        private Dmitriev_Gerber_PR11CollegeEntities _context;

        public StudentsListPage()
        {
            InitializeComponent();

            _context = DBHelper.GetContext();

            LoadData();
        }

        private void LoadData()
        {
            var groups = _context.StudyGroup.ToList();
            groups.Insert(0, new StudyGroup { Name = "Все группы" });
            CmbGroup.ItemsSource = groups;
            CmbGroup.SelectedIndex = 0;

            UpdateGrid();
        }

        private void UpdateGrid()
        {
            var students = _context.Student.ToList();

            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
                students = students.Where(s => s.LastName.ToLower().Contains(TxtSearch.Text.ToLower())).ToList();

            if (CmbGroup.SelectedIndex > 0)
            {
                var selectedGroup = CmbGroup.SelectedItem as StudyGroup;
                students = students.Where(s => s.GroupId == selectedGroup.GroupId).ToList();
            }

            GridStudents.ItemsSource = students;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => UpdateGrid();

        private void CmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateGrid();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditStudentPage(null)); 
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (GridStudents.SelectedItem is Student selected)
            {
                NavigationService.Navigate(new AddEditStudentPage(selected));
            }
            else
            {
                MessageBox.Show("Выберите студента!");
            }
        }
    }
}
