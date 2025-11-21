using AutoRepairApp1.Models; // Пространство имён проекта.AutoRepairApp1.Models
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace AutoRepairApp1.DataAccess // Пространство имён проекта.AutoRepairApp1.DataAccess
{
    public class DataService
    {
        private readonly AppDbContext _context;

        public DataService(AppDbContext context)
        {
            _context = context;
        }

        // --- Методы для Клиентов ---
        public List<Client> GetClients()
        {
            var clients = new List<Client>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT ClientId, FullName, Phone, Email FROM Clients ORDER BY FullName";
                using (var command = new SqlCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(new Client
                            {
                                ClientId = (int)reader["ClientId"],
                                FullName = reader["FullName"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString()
                            });
                        }
                    }
                }
            }
            return clients;
        }

        public Client GetClientByDetails(string fullName, string phone, string email)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                // Проверяем совпадение по всем трем полям
                string sql = "SELECT ClientId, FullName, Phone, Email FROM Clients WHERE FullName = @FullName AND Phone = @Phone AND Email = @Email";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FullName", fullName);
                    command.Parameters.AddWithValue("@Phone", phone);
                    command.Parameters.AddWithValue("@Email", email);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Client
                            {
                                ClientId = (int)reader["ClientId"],
                                FullName = reader["FullName"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public Client GetClientByEmail(string email)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT ClientId, FullName, Phone, Email FROM Clients WHERE Email = @Email";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Client
                            {
                                ClientId = (int)reader["ClientId"],
                                FullName = reader["FullName"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void AddClient(Client client)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "INSERT INTO Clients (FullName, Phone, Email) VALUES (@FullName, @Phone, @Email)";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FullName", client.FullName);
                    command.Parameters.AddWithValue("@Phone", client.Phone);
                    command.Parameters.AddWithValue("@Email", client.Email);
                    command.ExecuteNonQuery();
                }
            }
        }
        // --- Конец методов для Клиентов ---

        // --- Методы для Автомобилей ---
        public List<Car> GetCarsByClient(int clientId)
        {
            var cars = new List<Car>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT CarId, ClientId, VIN, Brand, Model, LicensePlate, VehicleType, PayloadCapacity, GrossWeight, BodyType FROM Cars WHERE ClientId = @ClientId ORDER BY Brand, Model";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ClientId", clientId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var licensePlateObj = reader["LicensePlate"];
                            string licensePlate = licensePlateObj != DBNull.Value ? licensePlateObj.ToString() : null;

                            var payloadCapacityObj = reader["PayloadCapacity"];
                            decimal? payloadCapacity = payloadCapacityObj != DBNull.Value ? (decimal)payloadCapacityObj : (decimal?)null;

                            var grossWeightObj = reader["GrossWeight"];
                            decimal? grossWeight = grossWeightObj != DBNull.Value ? (decimal)grossWeightObj : (decimal?)null;

                            var bodyTypeObj = reader["BodyType"];
                            string bodyType = bodyTypeObj != DBNull.Value ? bodyTypeObj.ToString() : null;

                            cars.Add(new Car
                            {
                                CarId = (int)reader["CarId"],
                                ClientId = (int)reader["ClientId"],
                                VIN = reader["VIN"].ToString(),
                                Brand = reader["Brand"].ToString(),
                                Model = reader["Model"].ToString(),
                                LicensePlate = licensePlate,
                                VehicleType = reader["VehicleType"].ToString(),
                                PayloadCapacity = payloadCapacity,
                                GrossWeight = grossWeight,
                                BodyType = bodyType
                            });
                        }
                    }
                }
            }
            return cars;
        }

        public Car GetCarByVIN(string vin)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT CarId, ClientId, VIN, Brand, Model, LicensePlate, VehicleType, PayloadCapacity, GrossWeight, BodyType FROM Cars WHERE VIN = @VIN";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@VIN", vin);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var licensePlateObj = reader["LicensePlate"];
                            string licensePlate = licensePlateObj != DBNull.Value ? licensePlateObj.ToString() : null;

                            var payloadCapacityObj = reader["PayloadCapacity"];
                            decimal? payloadCapacity = payloadCapacityObj != DBNull.Value ? (decimal)payloadCapacityObj : (decimal?)null;

                            var grossWeightObj = reader["GrossWeight"];
                            decimal? grossWeight = grossWeightObj != DBNull.Value ? (decimal)grossWeightObj : (decimal?)null;

                            var bodyTypeObj = reader["BodyType"];
                            string bodyType = bodyTypeObj != DBNull.Value ? bodyTypeObj.ToString() : null;

                            return new Car
                            {
                                CarId = (int)reader["CarId"],
                                ClientId = (int)reader["ClientId"],
                                VIN = reader["VIN"].ToString(),
                                Brand = reader["Brand"].ToString(),
                                Model = reader["Model"].ToString(),
                                LicensePlate = licensePlate,
                                VehicleType = reader["VehicleType"].ToString(),
                                PayloadCapacity = payloadCapacity,
                                GrossWeight = grossWeight,
                                BodyType = bodyType
                            };
                        }
                    }
                }
            }
            return null;
        }

        public Car GetCarByLicensePlate(string licensePlate)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT CarId, ClientId, VIN, Brand, Model, LicensePlate, VehicleType, PayloadCapacity, GrossWeight, BodyType FROM Cars WHERE LicensePlate = @LicensePlate";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@LicensePlate", licensePlate);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var licensePlateObj = reader["LicensePlate"];
                            string plate = licensePlateObj != DBNull.Value ? licensePlateObj.ToString() : null;

                            var payloadCapacityObj = reader["PayloadCapacity"];
                            decimal? payloadCapacity = payloadCapacityObj != DBNull.Value ? (decimal)payloadCapacityObj : (decimal?)null;

                            var grossWeightObj = reader["GrossWeight"];
                            decimal? grossWeight = grossWeightObj != DBNull.Value ? (decimal)grossWeightObj : (decimal?)null;

                            var bodyTypeObj = reader["BodyType"];
                            string bodyType = bodyTypeObj != DBNull.Value ? bodyTypeObj.ToString() : null;

                            return new Car
                            {
                                CarId = (int)reader["CarId"],
                                ClientId = (int)reader["ClientId"],
                                VIN = reader["VIN"].ToString(),
                                Brand = reader["Brand"].ToString(),
                                Model = reader["Model"].ToString(),
                                LicensePlate = plate,
                                VehicleType = reader["VehicleType"].ToString(),
                                PayloadCapacity = payloadCapacity,
                                GrossWeight = grossWeight,
                                BodyType = bodyType
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void AddCar(Car car)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "INSERT INTO Cars (ClientId, VIN, Brand, Model, LicensePlate, VehicleType, PayloadCapacity, GrossWeight, BodyType) VALUES (@ClientId, @VIN, @Brand, @Model, @LicensePlate, @VehicleType, @PayloadCapacity, @GrossWeight, @BodyType)";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ClientId", car.ClientId);
                    command.Parameters.AddWithValue("@VIN", car.VIN);
                    command.Parameters.AddWithValue("@Brand", car.Brand);
                    command.Parameters.AddWithValue("@Model", car.Model);
                    command.Parameters.AddWithValue("@LicensePlate", (object)car.LicensePlate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@VehicleType", car.VehicleType);
                    command.Parameters.AddWithValue("@PayloadCapacity", (object)car.PayloadCapacity ?? DBNull.Value);
                    command.Parameters.AddWithValue("@GrossWeight", (object)car.GrossWeight ?? DBNull.Value);
                    command.Parameters.AddWithValue("@BodyType", (object)car.BodyType ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        // --- Методы для Категорий ---
        public List<Category> GetCategories()
        {
            var categories = new List<Category>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT CategoryId, Name, Description FROM Categories ORDER BY Name";
                using (var command = new SqlCommand(sql, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var descriptionObj = reader["Description"];
                            string description = descriptionObj != DBNull.Value ? descriptionObj.ToString() : null;

                            categories.Add(new Category
                            {
                                CategoryId = (int)reader["CategoryId"],
                                Name = reader["Name"].ToString(),
                                Description = description
                            });
                        }
                    }
                }
            }
            return categories;
        }

        // --- Методы для Запчастей ---
        public List<Part> GetParts(int? categoryId = null)
        {
            var parts = new List<Part>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT PartId, Article, Name, Manufacturer, Price, StockQty, CategoryId, Description FROM Parts";
                if (categoryId.HasValue)
                {
                    sql += " WHERE CategoryId = @CategoryId";
                }
                sql += " ORDER BY Name";

                using (var command = new SqlCommand(sql, connection))
                {
                    if (categoryId.HasValue)
                    {
                        command.Parameters.AddWithValue("@CategoryId", categoryId.Value);
                    }
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var manufacturerObj = reader["Manufacturer"];
                            string manufacturer = manufacturerObj != DBNull.Value ? manufacturerObj.ToString() : null;

                            var categoryIdObj = reader["CategoryId"];
                            int? catId = categoryIdObj != DBNull.Value ? (int)categoryIdObj : (int?)null;

                            var descriptionObj = reader["Description"];
                            string description = descriptionObj != DBNull.Value ? descriptionObj.ToString() : null;

                            parts.Add(new Part
                            {
                                PartId = (int)reader["PartId"],
                                Article = reader["Article"].ToString(),
                                Name = reader["Name"].ToString(),
                                Manufacturer = manufacturer,
                                Price = (decimal)reader["Price"],
                                StockQty = (int)reader["StockQty"],
                                CategoryId = catId,
                                Description = description
                            });
                        }
                    }
                }
            }
            return parts;
        }

        public void AddPart(Part part)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "INSERT INTO Parts (Article, Name, Manufacturer, Price, StockQty, CategoryId, Description) VALUES (@Article, @Name, @Manufacturer, @Price, @StockQty, @CategoryId, @Description)";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Article", part.Article);
                    command.Parameters.AddWithValue("@Name", part.Name);
                    command.Parameters.AddWithValue("@Manufacturer", (object)part.Manufacturer ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Price", part.Price);
                    command.Parameters.AddWithValue("@StockQty", part.StockQty);
                    command.Parameters.AddWithValue("@CategoryId", (object)part.CategoryId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Description", (object)part.Description ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        // --- Методы для Работ ---
        public List<Work> GetWorks(int? categoryId = null)
        {
            var works = new List<Work>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "SELECT WorkId, Name, Description, Price, CategoryId FROM Works";
                if (categoryId.HasValue)
                {
                    sql += " WHERE CategoryId = @CategoryId";
                }
                sql += " ORDER BY Name";

                using (var command = new SqlCommand(sql, connection))
                {
                    if (categoryId.HasValue)
                    {
                        command.Parameters.AddWithValue("@CategoryId", categoryId.Value);
                    }
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var descriptionObj = reader["Description"];
                            string description = descriptionObj != DBNull.Value ? descriptionObj.ToString() : null;

                            var categoryIdObj = reader["CategoryId"];
                            int? catId = categoryIdObj != DBNull.Value ? (int)categoryIdObj : (int?)null;

                            works.Add(new Work
                            {
                                WorkId = (int)reader["WorkId"],
                                Name = reader["Name"].ToString(),
                                Description = description,
                                Price = (decimal)reader["Price"],
                                CategoryId = catId
                            });
                        }
                    }
                }
            }
            return works;
        }

        public void AddWork(Work work)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = "INSERT INTO Works (Name, Description, Price, CategoryId) VALUES (@Name, @Description, @Price, @CategoryId)";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", work.Name);
                    command.Parameters.AddWithValue("@Description", (object)work.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Price", work.Price);
                    command.Parameters.AddWithValue("@CategoryId", (object)work.CategoryId ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        // --- Методы для Заказов ---
        public List<Order> GetOrders(int? clientId = null)
        {
            var orders = new List<Order>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = @"
                    SELECT o.OrderId, o.CarId, o.OrderDate, o.Status, o.TotalAmount,
                           c.FullName AS ClientName, c.Phone AS ClientPhone, c.Email AS ClientEmail,
                           ca.VIN AS CarVIN, ca.Brand AS CarBrand, ca.Model AS CarModel, ca.LicensePlate AS CarLicensePlate
                    FROM Orders o
                    JOIN Cars ca ON o.CarId = ca.CarId
                    JOIN Clients c ON ca.ClientId = c.ClientId";

                if (clientId.HasValue)
                {
                    sql += " WHERE ca.ClientId = @ClientId";
                }
                sql += " ORDER BY o.OrderDate DESC";

                using (var command = new SqlCommand(sql, connection))
                {
                    if (clientId.HasValue)
                    {
                        command.Parameters.AddWithValue("@ClientId", clientId.Value);
                    }
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var carLicensePlateObj = reader["CarLicensePlate"];
                            string carLicensePlate = carLicensePlateObj != DBNull.Value ? carLicensePlateObj.ToString() : null;

                            var order = new Order
                            {
                                OrderId = (int)reader["OrderId"],
                                CarId = (int)reader["CarId"],
                                OrderDate = (DateTime)reader["OrderDate"],
                                Status = reader["Status"].ToString(),
                                TotalAmount = (decimal)reader["TotalAmount"],
                                Car = new Car
                                {
                                    VIN = reader["CarVIN"].ToString(),
                                    Brand = reader["CarBrand"].ToString(),
                                    Model = reader["CarModel"].ToString(),
                                    LicensePlate = carLicensePlate
                                },
                                Client = new Client
                                {
                                    FullName = reader["ClientName"].ToString(),
                                    Phone = reader["ClientPhone"].ToString(),
                                    Email = reader["ClientEmail"].ToString()
                                }
                            };
                            orders.Add(order);
                        }
                    }
                }
            }

            foreach (var order in orders)
            {
                order.OrderParts = GetOrderParts(order.OrderId);
                order.OrderWorks = GetOrderWorks(order.OrderId);
            }

            return orders;
        }

        public List<OrderPart> GetOrderParts(int orderId)
        {
            var orderParts = new List<OrderPart>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = @"
                    SELECT op.OrderPartId, op.OrderId, op.PartId, op.Quantity,
                           p.Article, p.Name AS PartName, p.Manufacturer, p.Price AS PartPrice, p.StockQty
                    FROM Orders_Parts op
                    JOIN Parts p ON op.PartId = p.PartId
                    WHERE op.OrderId = @OrderId";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var manufacturerObj = reader["Manufacturer"];
                            string manufacturer = manufacturerObj != DBNull.Value ? manufacturerObj.ToString() : null;

                            orderParts.Add(new OrderPart
                            {
                                OrderPartId = (int)reader["OrderPartId"],
                                OrderId = (int)reader["OrderId"],
                                PartId = (int)reader["PartId"],
                                Quantity = (int)reader["Quantity"],
                                Part = new Part
                                {
                                    PartId = (int)reader["PartId"],
                                    Article = reader["Article"].ToString(),
                                    Name = reader["PartName"].ToString(),
                                    Manufacturer = manufacturer,
                                    Price = (decimal)reader["PartPrice"],
                                    StockQty = (int)reader["StockQty"]
                                }
                            });
                        }
                    }
                }
            }
            return orderParts;
        }

        public List<OrderWork> GetOrderWorks(int orderId)
        {
            var orderWorks = new List<OrderWork>();
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = @"
                    SELECT ow.OrderWorkId, ow.OrderId, ow.WorkId,
                           w.Name AS WorkName, w.Description AS WorkDescription, w.Price AS WorkPrice
                    FROM Orders_Work ow
                    JOIN Works w ON ow.WorkId = w.WorkId
                    WHERE ow.OrderId = @OrderId";

                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var workDescriptionObj = reader["WorkDescription"];
                            string workDescription = workDescriptionObj != DBNull.Value ? workDescriptionObj.ToString() : null;

                            orderWorks.Add(new OrderWork
                            {
                                OrderWorkId = (int)reader["OrderWorkId"],
                                OrderId = (int)reader["OrderId"],
                                WorkId = (int)reader["WorkId"],
                                Work = new Work
                                {
                                    WorkId = (int)reader["WorkId"],
                                    Name = reader["WorkName"].ToString(),
                                    Description = workDescription,
                                    Price = (decimal)reader["WorkPrice"]
                                }
                            });
                        }
                    }
                }
            }
            return orderWorks;
        }

        public void AddOrder(Order order)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string sqlOrder = "INSERT INTO Orders (CarId, OrderDate, Status, TotalAmount) OUTPUT INSERTED.OrderId VALUES (@CarId, @OrderDate, @Status, @TotalAmount)";
                        using (var commandOrder = new SqlCommand(sqlOrder, connection, transaction))
                        {
                            commandOrder.Parameters.AddWithValue("@CarId", order.CarId);
                            commandOrder.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                            commandOrder.Parameters.AddWithValue("@Status", order.Status);
                            commandOrder.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                            order.OrderId = (int)commandOrder.ExecuteScalar();
                        }

                        if (order.OrderParts != null && order.OrderParts.Any())
                        {
                            string sqlOrderPart = "INSERT INTO Orders_Parts (OrderId, PartId, Quantity) VALUES (@OrderId, @PartId, @Quantity)";
                            foreach (var orderPart in order.OrderParts)
                            {
                                using (var commandPart = new SqlCommand(sqlOrderPart, connection, transaction))
                                {
                                    commandPart.Parameters.AddWithValue("@OrderId", order.OrderId);
                                    commandPart.Parameters.AddWithValue("@PartId", orderPart.PartId);
                                    commandPart.Parameters.AddWithValue("@Quantity", orderPart.Quantity);
                                    commandPart.ExecuteNonQuery();
                                }
                            }
                        }

                        if (order.OrderWorks != null && order.OrderWorks.Any())
                        {
                            string sqlOrderWork = "INSERT INTO Orders_Work (OrderId, WorkId) VALUES (@OrderId, @WorkId)";
                            foreach (var orderWork in order.OrderWorks)
                            {
                                using (var commandWork = new SqlCommand(sqlOrderWork, connection, transaction))
                                {
                                    commandWork.Parameters.AddWithValue("@OrderId", order.OrderId);
                                    commandWork.Parameters.AddWithValue("@WorkId", orderWork.WorkId);
                                    commandWork.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public decimal CalculateOrderTotal(List<OrderPart> parts, List<OrderWork> works)
        {
            decimal total = 0;
            if (parts != null)
            {
                foreach (var part in parts)
                {
                    total += part.Part.Price * part.Quantity;
                }
            }
            if (works != null)
            {
                foreach (var work in works)
                {
                    total += work.Work.Price;
                }
            }
            return total;
        }

        // --- Методы для поиска запчастей по автомобилю ---
        public List<Part> GetPartsByCarVIN(string vin)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = @"
                    SELECT p.PartId, p.Article, p.Name, p.Manufacturer, p.Price, p.StockQty, p.CategoryId, p.Description
                    FROM Parts p
                    JOIN CarParts cp ON p.PartId = cp.PartId
                    JOIN Cars c ON cp.CarId = c.CarId
                    WHERE c.VIN = @VIN";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@VIN", vin);
                    var parts = new List<Part>();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var manufacturerObj = reader["Manufacturer"];
                            string manufacturer = manufacturerObj != DBNull.Value ? manufacturerObj.ToString() : null;

                            var categoryIdObj = reader["CategoryId"];
                            int? catId = categoryIdObj != DBNull.Value ? (int)categoryIdObj : (int?)null;

                            var descriptionObj = reader["Description"];
                            string description = descriptionObj != DBNull.Value ? descriptionObj.ToString() : null;

                            parts.Add(new Part
                            {
                                PartId = (int)reader["PartId"],
                                Article = reader["Article"].ToString(),
                                Name = reader["Name"].ToString(),
                                Manufacturer = manufacturer,
                                Price = (decimal)reader["Price"],
                                StockQty = (int)reader["StockQty"],
                                CategoryId = catId,
                                Description = description
                            });
                        }
                    }
                    return parts;
                }
            }
        }

        public List<Part> GetPartsByCarLicensePlate(string licensePlate)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string sql = @"
                    SELECT p.PartId, p.Article, p.Name, p.Manufacturer, p.Price, p.StockQty, p.CategoryId, p.Description
                    FROM Parts p
                    JOIN CarParts cp ON p.PartId = cp.PartId
                    JOIN Cars c ON cp.CarId = c.CarId
                    WHERE c.LicensePlate = @LicensePlate";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@LicensePlate", licensePlate);
                    var parts = new List<Part>();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var manufacturerObj = reader["Manufacturer"];
                            string manufacturer = manufacturerObj != DBNull.Value ? manufacturerObj.ToString() : null;

                            var categoryIdObj = reader["CategoryId"];
                            int? catId = categoryIdObj != DBNull.Value ? (int)categoryIdObj : (int?)null;

                            var descriptionObj = reader["Description"];
                            string description = descriptionObj != DBNull.Value ? descriptionObj.ToString() : null;

                            parts.Add(new Part
                            {
                                PartId = (int)reader["PartId"],
                                Article = reader["Article"].ToString(),
                                Name = reader["Name"].ToString(),
                                Manufacturer = manufacturer,
                                Price = (decimal)reader["Price"],
                                StockQty = (int)reader["StockQty"],
                                CategoryId = catId,
                                Description = description
                            });
                        }
                    }
                    return parts;
                }
            }
        }
    }
}