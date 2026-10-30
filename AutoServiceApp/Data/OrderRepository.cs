using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using AutoServiceApp.Models;

namespace AutoServiceApp.Data
{
    /// <summary>Работа с заказ-нарядами (WorkOrders) и услугами заказа (OrderServices).</summary>
    public class OrderRepository
    {
        private const string SelectOrders =
            "SELECT wo.OrderID, wo.OrderDate, wo.PlannedDate, wo.ClosedDate, wo.CarID, " +
            "car.Brand + ' ' + car.Model + ', ' + car.PlateNumber, c.ClientID, c.FullName, " +
            "wo.MasterID, m.FullName, wo.Status, wo.Reason, wo.TotalAmount " +
            "FROM WorkOrders wo " +
            "JOIN Cars car ON wo.CarID = car.CarID " +
            "JOIN Clients c ON car.ClientID = c.ClientID " +
            "JOIN Masters m ON wo.MasterID = m.MasterID ";

        /// <summary>Список заказов. Если указан clientId, возвращаются только заказы этого клиента.</summary>
        public List<Order> GetAll(int? clientId)
        {
            var list = new List<Order>();
            string sql = SelectOrders + (clientId.HasValue ? "WHERE c.ClientID = @ClientID " : "") +
                         "ORDER BY wo.OrderDate DESC, wo.OrderID DESC";
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(sql, con))
                {
                    if (clientId.HasValue) cmd.Parameters.AddWithValue("@ClientID", clientId.Value);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(ReadOrder(r));
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
            return list;
        }

        public List<OrderItem> GetItems(int orderId)
        {
            var list = new List<OrderItem>();
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(
                    "SELECT os.ServiceID, s.ServiceName, os.ActualPrice, os.Quantity " +
                    "FROM OrderServices os JOIN Services s ON os.ServiceID = s.ServiceID " +
                    "WHERE os.OrderID = @OrderID", con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new OrderItem
                            {
                                ServiceID = r.GetInt32(0),
                                ServiceName = r.GetString(1),
                                Price = r.GetDecimal(2),
                                Quantity = r.GetInt32(3)
                            });
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
            return list;
        }

        /// <summary>Оформление нового заказ-наряда вместе с услугами (одна транзакция).</summary>
        public int Create(Order order, IList<OrderItem> items)
        {
            try
            {
                using (var con = Db.Open())
                using (var tr = con.BeginTransaction())
                {
                    try
                    {
                        var cmd = new SqlCommand(
                            "INSERT INTO WorkOrders (OrderDate, PlannedDate, CarID, MasterID, Status, Reason, TotalAmount) " +
                            "OUTPUT INSERTED.OrderID " +
                            "VALUES (@OrderDate, @PlannedDate, @CarID, @MasterID, N'Открыт', @Reason, @Total)", con, tr);
                        cmd.Parameters.AddWithValue("@OrderDate", DateTime.Today);
                        cmd.Parameters.AddWithValue("@PlannedDate", Db.ToDb(order.PlannedDate));
                        cmd.Parameters.AddWithValue("@CarID", order.CarID);
                        cmd.Parameters.AddWithValue("@MasterID", order.MasterID);
                        cmd.Parameters.AddWithValue("@Reason", Db.ToDb(order.Reason));
                        cmd.Parameters.AddWithValue("@Total", items.Sum(i => i.Sum));
                        int orderId = (int)cmd.ExecuteScalar();

                        InsertItems(con, tr, orderId, items);
                        tr.Commit();
                        return orderId;
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        /// <summary>Редактирование заказ-наряда: шапка заказа и полный список услуг.</summary>
        public void Update(Order order, IList<OrderItem> items)
        {
            try
            {
                using (var con = Db.Open())
                using (var tr = con.BeginTransaction())
                {
                    try
                    {
                        var del = new SqlCommand("DELETE FROM OrderServices WHERE OrderID = @OrderID", con, tr);
                        del.Parameters.AddWithValue("@OrderID", order.OrderID);
                        del.ExecuteNonQuery();

                        InsertItems(con, tr, order.OrderID, items);

                        // Итог = услуги + запчасти, уже списанные по заказу
                        var cmd = new SqlCommand(
                            "UPDATE WorkOrders SET PlannedDate = @PlannedDate, ClosedDate = @ClosedDate, " +
                            "CarID = @CarID, MasterID = @MasterID, Status = @Status, Reason = @Reason, " +
                            "TotalAmount = @ServicesSum + (SELECT ISNULL(SUM(Quantity * ActualPrice), 0) " +
                            "FROM OrderParts WHERE OrderID = @OrderID) " +
                            "WHERE OrderID = @OrderID", con, tr);
                        cmd.Parameters.AddWithValue("@PlannedDate", Db.ToDb(order.PlannedDate));
                        cmd.Parameters.AddWithValue("@ClosedDate", Db.ToDb(order.ClosedDate));
                        cmd.Parameters.AddWithValue("@CarID", order.CarID);
                        cmd.Parameters.AddWithValue("@MasterID", order.MasterID);
                        cmd.Parameters.AddWithValue("@Status", order.Status);
                        cmd.Parameters.AddWithValue("@Reason", Db.ToDb(order.Reason));
                        cmd.Parameters.AddWithValue("@ServicesSum", items.Sum(i => i.Sum));
                        cmd.Parameters.AddWithValue("@OrderID", order.OrderID);
                        cmd.ExecuteNonQuery();

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        /// <summary>Отмена заказа клиентом: возможна только для заказа в статусе «Открыт».</summary>
        public bool Cancel(int orderId)
        {
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(
                    "UPDATE WorkOrders SET Status = N'Отменён' WHERE OrderID = @OrderID AND Status = N'Открыт'", con))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        /// <summary>Удаление заказа вместе со связанными записями (одна транзакция).</summary>
        public void Delete(int orderId)
        {
            string[] tables = { "Payments", "OrderParts", "OrderServices", "WorkOrders" };
            try
            {
                using (var con = Db.Open())
                using (var tr = con.BeginTransaction())
                {
                    try
                    {
                        foreach (var table in tables)
                        {
                            var cmd = new SqlCommand("DELETE FROM " + table + " WHERE OrderID = @OrderID", con, tr);
                            cmd.Parameters.AddWithValue("@OrderID", orderId);
                            cmd.ExecuteNonQuery();
                        }
                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        private static void InsertItems(SqlConnection con, SqlTransaction tr, int orderId, IList<OrderItem> items)
        {
            foreach (var item in items)
            {
                var cmd = new SqlCommand(
                    "INSERT INTO OrderServices (OrderID, ServiceID, Quantity, ActualPrice) " +
                    "VALUES (@OrderID, @ServiceID, @Quantity, @Price)", con, tr);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.Parameters.AddWithValue("@ServiceID", item.ServiceID);
                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.ExecuteNonQuery();
            }
        }

        private static Order ReadOrder(SqlDataReader r)
        {
            return new Order
            {
                OrderID = r.GetInt32(0),
                OrderDate = r.GetDateTime(1),
                PlannedDate = r.IsDBNull(2) ? (DateTime?)null : r.GetDateTime(2),
                ClosedDate = r.IsDBNull(3) ? (DateTime?)null : r.GetDateTime(3),
                CarID = r.GetInt32(4),
                CarDisplay = r.GetString(5),
                ClientID = r.GetInt32(6),
                ClientName = r.GetString(7),
                MasterID = r.GetInt32(8),
                MasterName = r.GetString(9),
                Status = r.GetString(10),
                Reason = r.IsDBNull(11) ? "" : r.GetString(11),
                TotalAmount = r.GetDecimal(12)
            };
        }
    }
}
