using System;

namespace HakatonApp.Models
{
    // Модель объекта контроля
    public class ControlObject
    {
        public int Id { get; set; }              // Уникальный ID
        public string Name { get; set; } = "";   // Наименование
        public string Address { get; set; } = ""; // Адрес
        public string Status { get; set; } = "";  // Статус
        public DateTime ControlDate { get; set; } // Контрольная дата
        public string Description { get; set; } = ""; // Описание

        // Свойство для отображения даты в коротком формате
        public string ControlDateString => ControlDate.ToShortDateString();

        // Создание копии объекта (для редактирования)
        public ControlObject Clone()
        {
            return new ControlObject
            {
                Id = this.Id,
                Name = this.Name,
                Address = this.Address,
                Status = this.Status,
                ControlDate = this.ControlDate,
                Description = this.Description
            };
        }
    }
}