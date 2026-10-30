using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AutoServiceApp.Data;
using AutoServiceApp.Models;
using AutoServiceApp.Services;

namespace AutoServiceApp.Pages
{
    /// <summary>
    /// Управление заказами. Клиент видит только свои заказы и может отменить открытый заказ,
    /// менеджер видит и редактирует все заказы, администратор дополнительно может удалять.
    /// </summary>
    public partial class OrdersPage : Page
    {
        private const string AllStatuses = "Все статусы";
        private readonly OrderRepository _orders = new OrderRepository();
        private List<Order> _allOrders = new List<Order>();
        private bool _loaded;

        public OrdersPage()
        {
            InitializeComponent();

            var statuses = new List<string> { AllStatuses };
            statuses.AddRange(Order.Statuses);
            StatusFilterBox.ItemsSource = statuses;
            StatusFilterBox.SelectedIndex = 0;

            TitleText.Text = Session.CanViewAllOrders ? "Заказ-наряды" : "Мои заказы";
            ClientColumn.Visibility = Session.CanViewAllOrders ? Visibility.Visible : Visibility.Collapsed;
            OpenButton.Content = Session.CanEditOrders ? "Редактировать" : "Подробнее";
            CancelOrderButton.Visibility = Session.CanCancelOwnOrder ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = Session.CanDeleteOrders ? Visibility.Visible : Visibility.Collapsed;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                int? clientId = Session.CanViewAllOrders ? (int?)null : Session.CurrentUser.ClientID;
                _allOrders = _orders.GetAll(clientId);
            }
            catch (AppDataException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            _loaded = true;
            ApplyFilter();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (_loaded) ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<Order> query = _allOrders;

            string search = SearchBox.Text.Trim().ToLower();
            if (search.Length > 0)
                query = query.Where(o => o.ClientName.ToLower().Contains(search)
                                      || o.CarDisplay.ToLower().Contains(search)
                                      || o.Reason.ToLower().Contains(search));

            string status = StatusFilterBox.SelectedItem as string;
            if (status != null && status != AllStatuses)
                query = query.Where(o => o.Status == status);

            var result = query.ToList();
            OrdersGrid.ItemsSource = result;
            CountText.Text = "Заказов: " + result.Count + ", на сумму " + result.Sum(o => o.TotalAmount).ToString("N2") + " ₽";
        }

        private Order SelectedOrder()
        {
            var order = OrdersGrid.SelectedItem as Order;
            if (order == null)
                MessageBox.Show("Выберите заказ в таблице.", "Заказы", MessageBoxButton.OK, MessageBoxImage.Information);
            return order;
        }

        private void NewButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.Go(new OrderEditPage(null));
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var order = SelectedOrder();
            if (order != null) Navigator.Go(new OrderEditPage(order));
        }

        private void OrdersGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var order = OrdersGrid.SelectedItem as Order;
            if (order != null) Navigator.Go(new OrderEditPage(order));
        }

        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var order = SelectedOrder();
            if (order == null) return;
            if (order.Status != "Открыт")
            {
                MessageBox.Show("Отменить можно только заказ в статусе «Открыт».", "Отмена заказа",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show("Отменить заказ № " + order.OrderID + "?", "Отмена заказа",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            try
            {
                if (!_orders.Cancel(order.OrderID))
                    MessageBox.Show("Заказ уже взят в работу и не может быть отменён.", "Отмена заказа",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadData();
            }
            catch (AppDataException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.CanDeleteOrders) return;
            var order = SelectedOrder();
            if (order == null) return;

            if (MessageBox.Show("Удалить заказ № " + order.OrderID + " вместе с услугами, запчастями и оплатой?\n" +
                                "Действие нельзя отменить.", "Удаление заказа",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            try
            {
                _orders.Delete(order.OrderID);
                LoadData();
            }
            catch (AppDataException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
