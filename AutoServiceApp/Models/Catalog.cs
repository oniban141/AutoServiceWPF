namespace AutoServiceApp.Models
{
    public class Service
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationMin { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }

        public string Display
        {
            get { return ServiceName + " – " + Price.ToString("N2") + " ₽"; }
        }
    }

    public class ServiceCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
    }

    public class Client
    {
        public int ClientID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }

        public string Display
        {
            get { return FullName + " (" + Phone + ")"; }
        }
    }

    public class Car
    {
        public int CarID { get; set; }
        public string PlateNumber { get; set; }
        public string VIN { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public int ClientID { get; set; }

        public string Display
        {
            get { return Brand + " " + Model + ", " + PlateNumber; }
        }
    }

    public class Master
    {
        public int MasterID { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }

        public string Display
        {
            get { return FullName + " – " + Specialization; }
        }
    }
}
