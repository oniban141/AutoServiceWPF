using System;
using System.ComponentModel;

namespace AutoServiceApp.Models
{
    /// <summary>Заказ-наряд (таблица WorkOrders) с данными для отображения.</summary>
    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? PlannedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
        public int CarID { get; set; }
        public string CarDisplay { get; set; }
        public int ClientID { get; set; }
        public string ClientName { get; set; }
        public int MasterID { get; set; }
        public string MasterName { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
        public decimal TotalAmount { get; set; }

        public static readonly string[] Statuses = { "Открыт", "В работе", "Закрыт", "Отменён" };
    }

    /// <summary>Строка услуги в заказе (таблица OrderServices).</summary>
    public class OrderItem : INotifyPropertyChanged
    {
        private int _quantity = 1;

        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }

        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value < 1 || value > 100)
                    throw new ArgumentException("Количество должно быть от 1 до 100");
                _quantity = value;
                OnPropertyChanged("Quantity");
                OnPropertyChanged("Sum");
            }
        }

        public decimal Sum
        {
            get { return Price * Quantity; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(name));
        }
    }
}
