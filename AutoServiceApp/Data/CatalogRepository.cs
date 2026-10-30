using System.Collections.Generic;
using System.Data.SqlClient;
using AutoServiceApp.Models;

namespace AutoServiceApp.Data
{
    /// <summary>Справочники: услуги, категории, клиенты, автомобили, мастера.</summary>
    public class CatalogRepository
    {
        public List<Service> GetServices()
        {
            return Query(
                "SELECT s.ServiceID, s.ServiceName, s.Description, s.Price, s.DurationMin, s.CategoryID, c.CategoryName " +
                "FROM Services s JOIN ServiceCategories c ON s.CategoryID = c.CategoryID ORDER BY s.ServiceName",
                null,
                r => new Service
                {
                    ServiceID = r.GetInt32(0),
                    ServiceName = r.GetString(1),
                    Description = r.IsDBNull(2) ? "" : r.GetString(2),
                    Price = r.GetDecimal(3),
                    DurationMin = r.GetInt32(4),
                    CategoryID = r.GetInt32(5),
                    CategoryName = r.GetString(6)
                });
        }

        public List<ServiceCategory> GetCategories()
        {
            return Query("SELECT CategoryID, CategoryName FROM ServiceCategories ORDER BY CategoryName", null,
                r => new ServiceCategory { CategoryID = r.GetInt32(0), CategoryName = r.GetString(1) });
        }

        public List<Client> GetClients()
        {
            return Query("SELECT ClientID, FullName, Phone FROM Clients ORDER BY FullName", null,
                r => new Client { ClientID = r.GetInt32(0), FullName = r.GetString(1), Phone = r.GetString(2) });
        }

        public List<Master> GetMasters()
        {
            return Query("SELECT MasterID, FullName, Specialization FROM Masters ORDER BY FullName", null,
                r => new Master { MasterID = r.GetInt32(0), FullName = r.GetString(1), Specialization = r.GetString(2) });
        }

        public List<Car> GetCars(int clientId)
        {
            return Query(
                "SELECT CarID, PlateNumber, VIN, Brand, Model, Year, Color, ClientID FROM Cars " +
                "WHERE ClientID = @ClientID ORDER BY Brand, Model",
                cmd => cmd.Parameters.AddWithValue("@ClientID", clientId),
                r => new Car
                {
                    CarID = r.GetInt32(0),
                    PlateNumber = r.GetString(1),
                    VIN = r.GetString(2),
                    Brand = r.GetString(3),
                    Model = r.GetString(4),
                    Year = r.GetInt32(5),
                    Color = r.IsDBNull(6) ? "" : r.GetString(6),
                    ClientID = r.GetInt32(7)
                });
        }

        public bool CarExists(string plateNumber, string vin)
        {
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Cars WHERE PlateNumber = @Plate OR VIN = @VIN", con))
                {
                    cmd.Parameters.AddWithValue("@Plate", plateNumber);
                    cmd.Parameters.AddWithValue("@VIN", vin);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        public int AddCar(Car car)
        {
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(
                    "INSERT INTO Cars (PlateNumber, VIN, Brand, Model, Year, Color, ClientID) " +
                    "OUTPUT INSERTED.CarID VALUES (@Plate, @VIN, @Brand, @Model, @Year, @Color, @ClientID)", con))
                {
                    cmd.Parameters.AddWithValue("@Plate", car.PlateNumber);
                    cmd.Parameters.AddWithValue("@VIN", car.VIN);
                    cmd.Parameters.AddWithValue("@Brand", car.Brand);
                    cmd.Parameters.AddWithValue("@Model", car.Model);
                    cmd.Parameters.AddWithValue("@Year", car.Year);
                    cmd.Parameters.AddWithValue("@Color", Db.ToDb(car.Color));
                    cmd.Parameters.AddWithValue("@ClientID", car.ClientID);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        private static List<T> Query<T>(string sql, System.Action<SqlCommand> setParams, System.Func<SqlDataReader, T> map)
        {
            var list = new List<T>();
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(sql, con))
                {
                    if (setParams != null) setParams(cmd);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(map(r));
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
            return list;
        }
    }
}
