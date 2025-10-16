using Grocery.Core.Data.Helpers;
using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using Microsoft.Data.Sqlite;

namespace Grocery.Core.Data.Repositories
{
    public class ProductRepository : DatabaseConnection, IProductRepository
    {
        private readonly List<Product> products;

        public ProductRepository()
        {
            products = [];

            // Tabel aanmaken en seed data toevoegen (alleen bij eerste run)
            CreateTable(@"CREATE TABLE IF NOT EXISTS Product (
                                [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                                [Name] TEXT NOT NULL,
                                [Stock] INTEGER NOT NULL,
                                [ShelfLife] TEXT NOT NULL,
                                [Price] REAL NOT NULL)");
            List<string> insertQueries = [
                @"INSERT OR IGNORE INTO Product(Id, Name, Stock, ShelfLife, Price) VALUES(1, 'Melk', 300, '2025-09-25', 0.95)",
                @"INSERT OR IGNORE INTO Product(Id, Name, Stock, ShelfLife, Price) VALUES(2, 'Kaas', 100, '2025-09-30', 7.98)",
                @"INSERT OR IGNORE INTO Product(Id, Name, Stock, ShelfLife, Price) VALUES(3, 'Brood', 400, '2025-09-12', 2.19)",
                @"INSERT OR IGNORE INTO Product(Id, Name, Stock, ShelfLife, Price) VALUES(4, 'Cornflakes', 0, '2025-12-31', 1.48)"
            ];
            InsertMultipleWithTransaction(insertQueries);

            // Cache vullen
            GetAll();
        }

        public List<Product> GetAll()
        {
            products.Clear();
            string selectQuery = "SELECT Id, Name, Stock, ShelfLife, Price FROM Product ORDER BY Id";
            OpenConnection();
            using (SqliteCommand command = new(selectQuery, Connection))
            {
                SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    int stock = reader.GetInt32(2);
                    string shelf = reader.GetString(3);
                    DateOnly shelfLife = DateOnly.Parse(shelf);
                    decimal price = reader.GetDecimal(4);
                    products.Add(new Product(id, name, stock, shelfLife, price));
                }
            }
            CloseConnection();
            return products;
        }

        public Product? Get(int id)
        {
            Product? result = null;
            string selectQuery = $"SELECT Id, Name, Stock, ShelfLife, Price FROM Product WHERE Id = {id}";
            OpenConnection();
            using (SqliteCommand command = new(selectQuery, Connection))
            {
                SqliteDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int pid = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    int stock = reader.GetInt32(2);
                    string shelf = reader.GetString(3);
                    DateOnly shelfLife = DateOnly.Parse(shelf);
                    decimal price = reader.GetDecimal(4);
                    result = new Product(pid, name, stock, shelfLife, price);
                }
            }
            CloseConnection();
            return result;
        }

        public Product Add(Product item)
        {
            string insertQuery = @"INSERT INTO Product(Name, Stock, ShelfLife, Price)
                                   VALUES(@Name, @Stock, @ShelfLife, @Price) Returning RowId;";
            OpenConnection();
            using (SqliteCommand command = new(insertQuery, Connection))
            {
                command.Parameters.AddWithValue("Name", item.Name);
                command.Parameters.AddWithValue("Stock", item.Stock);
                command.Parameters.AddWithValue("ShelfLife", item.ShelfLife.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("Price", item.Price);
                item.Id = Convert.ToInt32(command.ExecuteScalar());
            }
            CloseConnection();
            products.Add(item);
            return item;
        }

        public Product? Delete(Product item)
        {
            string deleteQuery = $"DELETE FROM Product WHERE Id = {item.Id};";
            OpenConnection();
            Connection.ExecuteNonQuery(deleteQuery);
            CloseConnection();
            Product? cached = products.FirstOrDefault(p => p.Id == item.Id);
            if (cached != null) products.Remove(cached);
            return item;
        }

        public Product? Update(Product item)
        {
            string updateQuery = @"UPDATE Product SET 
                                       Name = @Name,
                                       Stock = @Stock,
                                       ShelfLife = @ShelfLife,
                                       Price = @Price
                                   WHERE Id = @Id;";
            OpenConnection();
            using (SqliteCommand command = new(updateQuery, Connection))
            {
                command.Parameters.AddWithValue("Id", item.Id);
                command.Parameters.AddWithValue("Name", item.Name);
                command.Parameters.AddWithValue("Stock", item.Stock);
                command.Parameters.AddWithValue("ShelfLife", item.ShelfLife.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("Price", item.Price);
                command.ExecuteNonQuery();
            }
            CloseConnection();

            var product = products.FirstOrDefault(p => p.Id == item.Id);
            if (product == null)
            {
                products.Add(item);
                return item;
            }

            product.Name = item.Name;
            product.Stock = item.Stock;
            product.ShelfLife = item.ShelfLife;
            product.Price = item.Price;
            return product;
        }
    }
}
