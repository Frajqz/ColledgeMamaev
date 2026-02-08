using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using CollegeManagementApp.Data;
using System.Windows.Controls;
using CollegeManagementApp.Models;

namespace CollegeManagementApp
{
    public partial class EquipmentEditDialog : Window
    {
        public Equipment Equipment { get; }
        public List<Classroom> AvailableClassrooms { get; }

        public EquipmentEditDialog(Equipment existingEquipment = null,
                                   List<Classroom> classrooms = null)
        {
            InitializeComponent();

            AvailableClassrooms = classrooms ?? new List<Classroom>();
            InitializeClassroomComboBox();

            Equipment = InitializeEquipment(existingEquipment);
            Title = DetermineTitle(existingEquipment);

            SetupInitialUIState();
        }

        private void InitializeClassroomComboBox()
        {
            var classroomOptions = new List<Classroom>
            {
                new Classroom { ClassroomID = 0, RoomNumber = "Не установлено" }
            };
            classroomOptions.AddRange(AvailableClassrooms);

            ClassroomComboBox.ItemsSource = classroomOptions;
            ClassroomComboBox.DisplayMemberPath = "RoomNumber";
            ClassroomComboBox.SelectedValuePath = "ClassroomID";
        }

        private Equipment InitializeEquipment(Equipment existingEquipment)
        {
            return existingEquipment ?? new Equipment
            {
                PurchaseDate = DateTime.Now,
                Condition = "Отличное"
            };
        }

        private string DetermineTitle(Equipment equipment)
        {
            return equipment == null ? "Добавление оборудования" : "Редактирование оборудования";
        }

        private void SetupInitialUIState()
        {
            if (Equipment.EquipmentID == 0) // Новое оборудование
            {
                PurchaseDatePicker.SelectedDate = Equipment.PurchaseDate;
                ConditionComboBox.SelectedIndex = 0;
                ClassroomComboBox.SelectedIndex = 0;
            }
            else // Редактирование существующего
            {
                NameTextBox.Text = Equipment.EquipmentName;
                InventoryTextBox.Text = Equipment.InventoryNumber;
                PurchaseDatePicker.SelectedDate = Equipment.PurchaseDate;

                SelectComboBoxItem(ConditionComboBox, Equipment.Condition);
                SelectClassroom(Equipment.ClassroomID);
            }
        }

        private void SelectComboBoxItem(ComboBox comboBox, string targetValue)
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                var item = comboBox.Items[i] as ComboBoxItem;
                if (item?.Content.ToString() == targetValue)
                {
                    comboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void SelectClassroom(int classroomId)
        {
            foreach (Classroom classroom in ClassroomComboBox.Items)
            {
                if (classroom.ClassroomID == classroomId)
                {
                    ClassroomComboBox.SelectedItem = classroom;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAndUpdateEquipment()) return;

            DialogResult = true;
            Close();
        }

        private bool ValidateAndUpdateEquipment()
        {
            UpdateEquipmentFromUI();

            if (!ValidateRequiredFields()) return false;
            if (!ValidateDateSelection()) return false;

            UpdateConditionFromComboBox();
            UpdateClassroomFromSelection();

            return true;
        }

        private void UpdateEquipmentFromUI()
        {
            Equipment.EquipmentName = NameTextBox.Text?.Trim();
            Equipment.InventoryNumber = InventoryTextBox.Text?.Trim();
        }

        private bool ValidateRequiredFields()
        {
            if (string.IsNullOrWhiteSpace(Equipment.EquipmentName))
            {
                ShowValidationError("Название оборудования обязательно");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Equipment.InventoryNumber))
            {
                ShowValidationError("Инвентарный номер обязателен");
                return false;
            }

            return true;
        }

        private bool ValidateDateSelection()
        {
            if (!PurchaseDatePicker.SelectedDate.HasValue)
            {
                ShowValidationError("Дата приобретения обязательна");
                return false;
            }

            Equipment.PurchaseDate = PurchaseDatePicker.SelectedDate.Value;
            return true;
        }

        private void UpdateConditionFromComboBox()
        {
            if (ConditionComboBox.SelectedItem is ComboBoxItem selectedCondition)
            {
                Equipment.Condition = selectedCondition.Content.ToString();
            }
        }

        private void UpdateClassroomFromSelection()
        {
            if (ClassroomComboBox.SelectedValue != null)
            {
                Equipment.ClassroomID = (int)ClassroomComboBox.SelectedValue;
            }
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