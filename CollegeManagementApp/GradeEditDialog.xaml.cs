using System;
using System.Collections.Generic;
using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class GradeEditDialog : Window
    {
        public Grade Grade { get; }
        public List<Discipline> AvailableDisciplines { get; }

        public GradeEditDialog(int studentId, List<Discipline> disciplines, Grade existingGrade = null)
        {
            InitializeComponent();

            AvailableDisciplines = disciplines;
            DataContext = this;

            Grade = existingGrade ?? CreateDefaultGrade(studentId);
            Title = existingGrade == null ? "Добавление оценки" : "Редактирование оценки";
        }

        private Grade CreateDefaultGrade(int studentId)
        {
            return new Grade
            {
                StudentID = studentId,
                GradeValue = 5,
                GradeType = "Экзамен",
                GradeDate = DateTime.Now
            };
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (Grade.DisciplineID == 0)
            {
                MessageBox.Show("Необходимо выбрать дисциплину", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}