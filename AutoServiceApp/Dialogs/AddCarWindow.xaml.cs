using System.Collections.Generic;
using System.Linq;
using System.Windows;
using AutoServiceApp.Data;
using AutoServiceApp.Models;
using AutoServiceApp.Services;

namespace AutoServiceApp.Dialogs
{
    /// <summary>Диалог добавления автомобиля клиенту.</summary>
    public partial class AddCarWindow : Window
    {
        private readonly int _clientId;
        private readonly CatalogRepository _catalog = new CatalogRepository();

        public int CreatedCarId { get; private set; }

        public AddCarWindow(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            int year;
            var errors = new List<string>
            {
                Validator.PlateNumber(PlateBox.Text),
                Validator.Vin(VinBox.Text),
                Validator.Required(BrandBox.Text, "Марка", 50),
                Validator.Required(ModelBox.Text, "Модель", 50),
                Validator.Year(YearBox.Text, out year)
            }.Where(x => x != null).ToList();

            if (errors.Count > 0)
            {
                ErrorText.Text = string.Join("\n", errors);
                return;
            }

            var car = new Car
            {
                PlateNumber = PlateBox.Text.Trim().ToUpper(),
                VIN = VinBox.Text.Trim().ToUpper(),
                Brand = BrandBox.Text.Trim(),
                Model = ModelBox.Text.Trim(),
                Year = year,
                Color = ColorBox.Text.Trim(),
                ClientID = _clientId
            };

            try
            {
                if (_catalog.CarExists(car.PlateNumber, car.VIN))
                {
                    ErrorText.Text = "Автомобиль с таким госномером или VIN уже есть в базе.";
                    return;
                }
                CreatedCarId = _catalog.AddCar(car);
                DialogResult = true;
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }
    }
}
