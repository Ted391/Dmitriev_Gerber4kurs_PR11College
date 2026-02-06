using Dmitriev_Gerber4kurs_PR11College.Model;
using Dmitriev_Gerber4kurs_PR11College.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Dmitriev_Gerber4kurs_PR11College.Pages
{
    /// <summary>
    /// Логика взаимодействия для SchedulePage.xaml
    /// </summary>
    public partial class SchedulePage : Page
    {
        private Dmitriev_Gerber_PR11CollegeEntities _context;

        public SchedulePage()
        {
            InitializeComponent();

            _context = DBHelper.GetContext();

            LoadDictionaries();
            UpdateSchedule();
        }

        private void LoadDictionaries()
        {
            CmbGroup.ItemsSource = _context.StudyGroup.ToList();
            CmbDiscipline.ItemsSource = _context.Discipline.ToList();
            CmbTeacher.ItemsSource = _context.Teacher.ToList();
            CmbClassroom.ItemsSource = _context.Classroom.ToList();
            CmbLessonNum.ItemsSource = new int[] { 1, 2, 3, 4, 5, 6 };
        }

        private void UpdateSchedule()
        {
            GridSchedule.ItemsSource = _context.Schedule.ToList();
        }

        private void BtnAddSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (DpDate.SelectedDate == null || CmbGroup.SelectedItem == null ||
                CmbClassroom.SelectedItem == null || CmbLessonNum.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            Schedule newLesson = new Schedule
            {
                DateLesson = DpDate.SelectedDate.Value,
                LessonNumber = (int)CmbLessonNum.SelectedItem,
                GroupId = (CmbGroup.SelectedItem as StudyGroup).GroupId,
                DisciplineId = (CmbDiscipline.SelectedItem as Discipline).DisciplineId,
                TeacherId = (CmbTeacher.SelectedItem as Teacher).TeacherId,
                ClassroomId = (CmbClassroom.SelectedItem as Classroom).ClassroomId
            };

            try
            {
                _context.Schedule.Add(newLesson);
                _context.SaveChanges();
                MessageBox.Show("Занятие добавлено!");
                UpdateSchedule();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.InnerException?.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
