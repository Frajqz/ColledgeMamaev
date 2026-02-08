using System;
using System.Windows;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class TeacherEditDialog : Window
    {
        public Teacher Teacher { get; }

        public TeacherEditDialog(Teacher existingTeacher = null)
        {
            InitializeComponent();

            Teacher = existingTeacher ?? CreateDefaultTeacher();
            Title = DetermineWindowTitle(existingTeacher);

            SetupUIFromTeacherData();
        }

        private Teacher CreateDefaultTeacher()
        {
            return new Teacher
            {
                HireDate = DateTime.Now,
                IsActive = true
            };
        }

        private string DetermineWindowTitle(Teacher teacher)
        {
            return teacher == null ? "Добавление нового преподавателя" : "Редактирование преподавателя";
        }

        private void SetupUIFromTeacherData()
        {
            if (Teacher.TeacherID == 0) // Новый преподаватель
            {
                HireDatePicker.SelectedDate = Teacher.HireDate;
                IsActiveCheckBox.IsChecked = true;
            }
            else // Редактирование существующего
            {
                PopulateUIFromTeacher();
            }
        }

        private void PopulateUIFromTeacher()
        {
            LastNameTextBox.Text = Teacher.LastName;
            FirstNameTextBox.Text = Teacher.FirstName;
            MiddleNameTextBox.Text = Teacher.MiddleName;
            PositionTextBox.Text = Teacher.Position;
            HireDatePicker.SelectedDate = Teacher.HireDate;
            IsActiveCheckBox.IsChecked = Teacher.IsActive;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAndSaveTeacher()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateAndSaveTeacher()
        {
            UpdateTeacherFromUI();

            if (!ValidateRequiredFields()) return false;
            if (!ValidateHireDate()) return false;

            UpdateIsActiveStatus();

            return true;
        }

        private void UpdateTeacherFromUI()
        {
            Teacher.LastName = LastNameTextBox.Text?.Trim();
            Teacher.FirstName = FirstNameTextBox.Text?.Trim();
            Teacher.MiddleName = MiddleNameTextBox.Text?.Trim();
            Teacher.Position = PositionTextBox.Text?.Trim();
        }

        private bool ValidateRequiredFields()
        {
            if (string.IsNullOrWhiteSpace(Teacher.LastName) ||
                string.IsNullOrWhiteSpace(Teacher.FirstName))
            {
                ShowValidationError("Фамилия и имя обязательны для заполнения");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Teacher.Position))
            {
                ShowValidationError("Должность обязательна");
                return false;
            }

            return true;
        }

        private bool ValidateHireDate()
        {
            if (!HireDatePicker.SelectedDate.HasValue)
            {
                ShowValidationError("Дата приема обязательна");
                return false;
            }

            Teacher.HireDate = HireDatePicker.SelectedDate.Value;
            return true;
        }

        private void UpdateIsActiveStatus()
        {
            Teacher.IsActive = IsActiveCheckBox.IsChecked ?? false;
        }

        private void ShowValidationError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}