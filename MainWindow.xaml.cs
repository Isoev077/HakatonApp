using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Xml.Linq;
using HakatonApp.Models;
using Microsoft.Win32;

namespace HakatonApp
{
    public partial class MainWindow : Window
    {
        // Коллекция объектов (автоматически обновляет таблицу)
        public ObservableCollection<ControlObject> Objects { get; set; } = new();

        // Счётчик для ID
        private int _nextId = 1;

        // Конструктор
        public MainWindow()
        {
            InitializeComponent();
            ObjectsGrid.ItemsSource = Objects;
            UpdateCounter();
        }

        // Добавление объекта
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ObjectEditWindow(new ControlObject { Id = _nextId++, ControlDate = DateTime.Now });
            if (dialog.ShowDialog() == true)
            {
                Objects.Add(dialog.EditedObject);
                UpdateCounter();
            }
        }

        // Редактирование объекта
        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ObjectsGrid.SelectedItem is ControlObject selected)
            {
                var dialog = new ObjectEditWindow(selected.Clone());
                if (dialog.ShowDialog() == true)
                {
                    var index = Objects.IndexOf(selected);
                    Objects[index] = dialog.EditedObject;
                    ObjectsGrid.Items.Refresh();
                    UpdateCounter();
                }
            }
            else
            {
                MessageBox.Show("Выберите объект для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Удаление объекта
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ObjectsGrid.SelectedItem is ControlObject selected)
            {
                if (MessageBox.Show($"Удалить объект '{selected.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Objects.Remove(selected);
                    UpdateCounter();
                }
            }
            else
            {
                MessageBox.Show("Выберите объект для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Загрузка из XML
        private void LoadXmlBtn_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new OpenFileDialog
            {
                Filter = "XML файлы (*.xml)|*.xml",
                Title = "Выберите XML файл с объектами"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var doc = XDocument.Load(openDialog.FileName);
                    foreach (var el in doc.Root.Elements("Object"))
                    {
                        var obj = new ControlObject
                        {
                            Id = _nextId++,
                            Name = el.Element("Name")?.Value ?? "Без имени",
                            Address = el.Element("Address")?.Value ?? "",
                            Status = el.Element("Status")?.Value ?? "Новый",
                            Description = el.Element("Description")?.Value ?? "",
                            ControlDate = DateTime.TryParse(el.Element("ControlDate")?.Value, out var dt) ? dt : DateTime.Now
                        };
                        Objects.Add(obj);
                    }
                    UpdateCounter();
                    MessageBox.Show($"Загружено {Objects.Count} объектов.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Обновление счётчика
        private void UpdateCounter()
        {
            var total = Objects.Count;
            var completed = Objects.Count(o => o.Status == "Завершен");
            CounterText.Text = $"Всего объектов: {total} | Исполнено: {completed}";
        }
    }
}