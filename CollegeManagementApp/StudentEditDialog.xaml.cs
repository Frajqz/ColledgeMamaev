using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class StudentEditDialog : Window
    {
        public Student Student { get; }
        public List<StudyGroup> AvailableGroups { get; }

        public StudentEditDialog(Student existingStudent = null, List<StudyGroup> groups = null)
        {
            InitializeComponent();

            AvailableGroups = groups ?? new List<StudyGroup>();
            InitializeGroupComboBox();

            Student = InitializeStudent(existingStudent);
            Title = DetermineWindowTitle(existingStudent);

            SetupUIFromStudentData();
        }

        private void InitializeGroupComboBox()
        {
            GroupComboBox.ItemsSource = AvailableGroups;
        }

        private Student InitializeStudent(Student existingStudent)
        {
            return existingStudent ?? CreateDefaultStudent();
        }

        private Student CreateDefaultStudent()
        {
            return new Student
            {
                BirthDate = DateTime.Now.AddYears(-18),
                EnrollmentDate = DateTime.Now,
                StudyForm = "Очная",
                IsActive = true
            };
        }

        private string DetermineWindowTitle(Student student)
        {
            return student == null ? "Добавление нового студента" : "Редактирование студента";
        }

        private void SetupUIFromStudentData()
        {
            if (Student.StudentID == 0) 
            {
                SetDefaultUIValues();
            }
            else 
            {
                PopulateUIFromStudent();
            }
        }

        private void SetDefaultUIValues()
        {
            if (AvailableGroups.Count > 0)
            {
                GroupComboBox.SelectedIndex = 0;
            }

            StudyFormComboBox.SelectedIndex = 0;
            BirthDatePicker.SelectedDate = Student.BirthDate;
            EnrollmentDatePicker.SelectedDate = Student.EnrollmentDate;
            IsActiveCheckBox.IsChecked = true;
        }

        private void PopulateUIFromStudent()
        {
            LastNameTextBox.Text = Student.LastName;
            FirstNameTextBox.Text = Student.FirstName;
            MiddleNameTextBox.Text = Student.MiddleName;
            BirthDatePicker.SelectedDate = Student.BirthDate;
            EnrollmentDatePicker.SelectedDate = Student.EnrollmentDate;
            IsActiveCheckBox.IsChecked = Student.IsActive;

            SelectStudyGroup();
            SelectStudyForm();
        }

        private void SelectStudyGroup()
        {
            var selectedGroup = AvailableGroups.FirstOrDefault(g => g.GroupID == Student.GroupID);
            if (selectedGroup != null)
            {
                GroupComboBox.SelectedItem = selectedGroup;
            }
        }

        private void SelectStudyForm()
        {
            for (int i = 0; i < StudyFormComboBox.Items.Count; i++)
            {
                var item = StudyFormComboBox.Items[i] as ComboBoxItem;
                if (item?.Content.ToString() == Student.StudyForm)
                {
                    StudyFormComboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAndSaveStudent()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateAndSaveStudent()
        {
            UpdateStudentFromUI();

            if (!ValidateRequiredFields()) return false;
            if (!ValidateDates()) return false;
            if (!ValidateGroupSelection()) return false;

            UpdateStudyFormFromComboBox();
            UpdateIsActiveStatus();

            return true;
        }

        private void UpdateStudentFromUI()
        {
            Student.LastName = LastNameTextBox.Text?.Trim();
            Student.FirstName = FirstNameTextBox.Text?.Trim();
            Student.MiddleName = MiddleNameTextBox.Text?.Trim();
        }

        private bool ValidateRequiredFields()
        {
            if (string.IsNullOrWhiteSpace(Student.LastName) ||
                string.IsNullOrWhiteSpace(Student.FirstName))
            {
                ShowValidationError("Фамилия и имя обязательны для заполнения");
                return false;
            }

            return true;
        }

        private bool ValidateDates()
        {
            if (!BirthDatePicker.SelectedDate.HasValue)
            {
                ShowValidationError("Дата рождения обязательна");
                return false;
            }
            Student.BirthDate = BirthDatePicker.SelectedDate.Value;

            if (!EnrollmentDatePicker.SelectedDate.HasValue)
            {
                ShowValidationError("Дата зачисления обязательна");
                return false;
            }
            Student.EnrollmentDate = EnrollmentDatePicker.SelectedDate.Value;

            return true;
        }

        private bool ValidateGroupSelection()
        {
            if (GroupComboBox.SelectedValue == null)
            {
                ShowValidationError("Необходимо выбрать группу");
                return false;
            }

            Student.GroupID = (int)GroupComboBox.SelectedValue;
            return true;
        }

        private void UpdateStudyFormFromComboBox()
        {
            if (StudyFormComboBox.SelectedItem is ComboBoxItem selectedForm)
            {
                Student.StudyForm = selectedForm.Content.ToString();
            }
        }

        private void UpdateIsActiveStatus()
        {
            Student.IsActive = IsActiveCheckBox.IsChecked ?? false;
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