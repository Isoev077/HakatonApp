using System;
using System.Windows;
using HakatonApp.Models;

namespace HakatonApp
{
    public partial class ObjectEditWindow : Window
    {
        // Редактируемый объект
        public ControlObject EditedObject { get; private set; }

        // Конструктор (заполняет поля)
        public ObjectEditWindow(ControlObject obj)
        {
            InitializeComponent();
            EditedObject = obj;

            NameBox.Text = obj.Name;
            AddressBox.Text = obj.Address;
            StatusBox.Text = obj.Status;
            DatePicker.SelectedDate = obj.ControlDate;
            DescriptionBox.Text = obj.Description;
        }

        // Сохранение
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите наименование объекта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EditedObject.Name = NameBox.Text.Trim();
            EditedObject.Address = AddressBox.Text.Trim();
            EditedObject.Status = StatusBox.Text;
            EditedObject.ControlDate = DatePicker.SelectedDate ?? DateTime.Now;
            EditedObject.Description = DescriptionBox.Text.Trim();

            DialogResult = true;
            Close();
        }

        // Отмена
        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}