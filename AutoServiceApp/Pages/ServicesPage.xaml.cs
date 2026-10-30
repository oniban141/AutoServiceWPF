using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AutoServiceApp.Data;
using AutoServiceApp.Models;
using AutoServiceApp.Services;

namespace AutoServiceApp.Pages
{
    /// <summary>Каталог услуг: доступен всем, включая неавторизованных пользователей.</summary>
    public partial class ServicesPage : Page
    {
        private readonly CatalogRepository _catalog = new CatalogRepository();
        private List<Service> _allServices = new List<Service>();
        private bool _loaded;

        public ServicesPage()
        {
            InitializeComponent();
            OrderButton.Visibility = Session.CanCreateOrder ? Visibility.Visible : Visibility.Collapsed;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allServices = _catalog.GetServices();
                var categories = _catalog.GetCategories();
                categories.Insert(0, new ServiceCategory { CategoryID = 0, CategoryName = "Все категории" });
                CategoryBox.ItemsSource = categories;
                CategoryBox.SelectedIndex = 0;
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
            IEnumerable<Service> query = _allServices;

            string search = SearchBox.Text.Trim().ToLower();
            if (search.Length > 0)
                query = query.Where(s => s.ServiceName.ToLower().Contains(search));

            var category = CategoryBox.SelectedItem as ServiceCategory;
            if (category != null && category.CategoryID != 0)
                query = query.Where(s => s.CategoryID == category.CategoryID);

            switch (SortBox.SelectedIndex)
            {
                case 1: query = query.OrderBy(s => s.Price); break;
                case 2: query = query.OrderByDescending(s => s.Price); break;
                default: query = query.OrderBy(s => s.ServiceName); break;
            }

            var result = query.ToList();
            ServicesList.ItemsSource = result;
            CountText.Text = "Показано " + result.Count + " из " + _allServices.Count;
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.GoIfAllowed(Session.CanCreateOrder, () => new OrderEditPage(null));
        }
    }
}
