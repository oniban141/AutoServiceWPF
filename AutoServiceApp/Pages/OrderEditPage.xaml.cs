using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AutoServiceApp.Data;
using AutoServiceApp.Models;
using AutoServiceApp.Services;
using AutoServiceApp.Dialogs;

namespace AutoServiceApp.Pages
{
    /// <summary>
    /// Оформление нового заказ-наряда (order == null) и просмотр/редактирование существующего.
    /// Клиент оформляет заказ только на себя, менеджер и администратор – на любого клиента
    /// и могут менять статус. Клиент открывает свой заказ только для просмотра.
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private readonly CatalogRepository _catalog = new CatalogRepository();
        private readonly OrderRepository _orders = new OrderRepository();
        private readonly ObservableCollection<OrderItem> _items = new ObservableCollection<OrderItem>();
        private readonly Order _order;
        private readonly bool _readOnly;

        private bool IsNew { get { return _order == null; } }

        public OrderEditPage(Order order)
        {
            InitializeComponent();
            _order = order;
            _readOnly = !IsNew && !Session.CanEditOrders;

            _items.CollectionChanged += (s, e) =>
            {
                if (e.NewItems != null)
                    foreach (OrderItem item in e.NewItems) item.PropertyChanged += Item_PropertyChanged;
                UpdateTotal();
            };
            ItemsGrid.ItemsSource = _items;
            StatusBox.ItemsSource = Order.Statuses;

            LoadData();
            ApplyMode();
        }

        private void LoadData()
        {
            try
            {
                MasterBox.ItemsSource = _catalog.GetMasters();
                ServiceBox.ItemsSource = _catalog.GetServices();

                List<Client> clients = _catalog.GetClients();
                if (!Session.CanViewAllOrders)
                    clients = clients.Where(c => c.ClientID == Session.CurrentUser.ClientID).ToList();
                ClientBox.ItemsSource = clients;

                if (IsNew)
                {
                    PlannedDatePicker.SelectedDate = DateTime.Today.AddDays(1);
                    if (clients.Count == 1) ClientBox.SelectedIndex = 0;
                    return;
                }

                ClientBox.SelectedItem = clients.FirstOrDefault(c => c.ClientID == _order.ClientID);
                CarBox.SelectedItem = ((List<Car>)CarBox.ItemsSource ?? new List<Car>())
                    .FirstOrDefault(c => c.CarID == _order.CarID);
                MasterBox.SelectedItem = ((List<Master>)MasterBox.ItemsSource).FirstOrDefault(m => m.MasterID == _order.MasterID);
                PlannedDatePicker.SelectedDate = _order.PlannedDate;
                ReasonBox.Text = _order.Reason;
                StatusBox.SelectedItem = _order.Status;

                foreach (var item in _orders.GetItems(_order.OrderID)) _items.Add(item);
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
                SaveButton.IsEnabled = false;
            }
        }

        private void ApplyMode()
        {
            if (IsNew)
            {
                TitleText.Text = "Оформление заказа";
            }
            else
            {
                TitleText.Text = "Заказ-наряд № " + _order.OrderID + " от " + _order.OrderDate.ToString("dd.MM.yyyy") +
                                 (_readOnly ? " (просмотр)" : "");
                StatusPanel.Visibility = Visibility.Visible;
            }

            // Клиента может выбирать только сотрудник
            ClientBox.IsEnabled = Session.CanViewAllOrders && !_readOnly;

            if (_readOnly)
            {
                FormPanel.IsEnabled = false;
                AddServicePanel.Visibility = Visibility.Collapsed;
                RemoveServiceButton.Visibility = Visibility.Collapsed;
                SaveButton.Visibility = Visibility.Collapsed;
                ItemsGrid.IsReadOnly = true;
            }
        }

        private void ClientBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var client = ClientBox.SelectedItem as Client;
            if (client == null)
            {
                CarBox.ItemsSource = null;
                return;
            }
            try
            {
                var cars = _catalog.GetCars(client.ClientID);
                CarBox.ItemsSource = cars;
                if (cars.Count == 1) CarBox.SelectedIndex = 0;
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }

        private void AddCarButton_Click(object sender, RoutedEventArgs e)
        {
            var client = ClientBox.SelectedItem as Client;
            if (client == null)
            {
                ErrorText.Text = "Сначала выберите клиента.";
                return;
            }

            var window = new AddCarWindow(client.ClientID) { Owner = Window.GetWindow(this) };
            if (window.ShowDialog() == true)
            {
                ClientBox_SelectionChanged(ClientBox, null);
                CarBox.SelectedItem = ((List<Car>)CarBox.ItemsSource).FirstOrDefault(c => c.CarID == window.CreatedCarId);
            }
        }

        private void AddServiceButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            var service = ServiceBox.SelectedItem as Service;
            if (service == null)
            {
                ErrorText.Text = "Выберите услугу из списка.";
                return;
            }

            int quantity;
            string error = Validator.Quantity(QuantityBox.Text, out quantity);
            if (error != null)
            {
                ErrorText.Text = error;
                return;
            }

            // Повторное добавление той же услуги увеличивает количество (в БД ключ OrderID + ServiceID)
            var existing = _items.FirstOrDefault(i => i.ServiceID == service.ServiceID);
            if (existing != null)
            {
                if (existing.Quantity + quantity > 100)
                {
                    ErrorText.Text = "Количество одной услуги в заказе не может быть больше 100.";
                    return;
                }
                existing.Quantity += quantity;
            }
            else
            {
                _items.Add(new OrderItem
                {
                    ServiceID = service.ServiceID,
                    ServiceName = service.ServiceName,
                    Price = service.Price,
                    Quantity = quantity
                });
            }
            QuantityBox.Text = "1";
        }

        private void RemoveServiceButton_Click(object sender, RoutedEventArgs e)
        {
            var item = ItemsGrid.SelectedItem as OrderItem;
            if (item == null)
            {
                ErrorText.Text = "Выберите услугу в таблице.";
                return;
            }
            item.PropertyChanged -= Item_PropertyChanged;
            _items.Remove(item);
        }

        private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            TotalText.Text = "Итого по услугам: " + _items.Sum(i => i.Sum).ToString("N2") + " ₽";
        }

        private List<string> Validate()
        {
            var errors = new List<string>();
            if (ClientBox.SelectedItem == null) errors.Add("Выберите клиента.");
            if (CarBox.SelectedItem == null) errors.Add("Выберите автомобиль или добавьте новый.");
            if (MasterBox.SelectedItem == null) errors.Add("Выберите мастера.");

            DateTime minDate = IsNew ? DateTime.Today : _order.OrderDate;
            if (PlannedDatePicker.SelectedDate == null)
                errors.Add("Укажите планируемую дату.");
            else if (PlannedDatePicker.SelectedDate.Value.Date < minDate)
                errors.Add("Планируемая дата не может быть раньше " + minDate.ToString("dd.MM.yyyy") + ".");
            else if (PlannedDatePicker.SelectedDate.Value.Date > DateTime.Today.AddYears(1))
                errors.Add("Планируемая дата не может быть позже чем через год.");

            if (_items.Count == 0) errors.Add("Добавьте в заказ хотя бы одну услугу.");
            if (Validation.GetHasError(ItemsGrid)) errors.Add("Исправьте количество в таблице услуг (от 1 до 100).");
            if (!IsNew && StatusBox.SelectedItem == null) errors.Add("Выберите статус.");
            return errors;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ItemsGrid.CommitEdit(DataGridEditingUnit.Row, true);
            var errors = Validate();
            if (errors.Count > 0)
            {
                ErrorText.Text = string.Join("\n", errors);
                return;
            }

            var order = new Order
            {
                OrderID = IsNew ? 0 : _order.OrderID,
                CarID = ((Car)CarBox.SelectedItem).CarID,
                MasterID = ((Master)MasterBox.SelectedItem).MasterID,
                PlannedDate = PlannedDatePicker.SelectedDate.Value.Date,
                Reason = ReasonBox.Text,
                Status = IsNew ? "Открыт" : (string)StatusBox.SelectedItem
            };

            try
            {
                if (IsNew)
                {
                    int id = _orders.Create(order, _items.ToList());
                    MessageBox.Show("Заказ-наряд № " + id + " оформлен.", "Заказ",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Дата закрытия ставится при переводе в статус «Закрыт»
                    order.ClosedDate = order.Status == "Закрыт" ? (_order.ClosedDate ?? DateTime.Today) : (DateTime?)null;
                    _orders.Update(order, _items.ToList());
                    MessageBox.Show("Изменения сохранены.", "Заказ",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                Navigator.Go(new OrdersPage());
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_readOnly && (_items.Count > 0 || !string.IsNullOrWhiteSpace(ReasonBox.Text)))
            {
                var answer = MessageBox.Show("Несохранённые изменения будут потеряны. Выйти?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (answer != MessageBoxResult.Yes) return;
            }
            Navigator.Back();
        }
    }
}
