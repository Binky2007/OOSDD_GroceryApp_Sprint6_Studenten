using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using Microsoft.Data.Sqlite;

namespace Grocery.Core.Data.Repositories
{
    public class ProductRepository : DatabaseConnection, IProductRepository
    {
        private readonly List<Product> products = new();
        public ProductRepository()
        {
            
            CreateTable(@"CREATE TABLE IF NOT EXISTS Product(
                            [Id] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                            [Name] NVARCHAR(80) UNIQUE NOT NULL,
                            [Stock] INTEGER NOT NULL,
                            [Shelflife] DATE NOT NULL,
                            [Price] INTEGER NOT NULL)");
            
            List<string> insertQueries = [@"INSERT OR IGNORE INTO Product(Name, Stock, Shelflife, Price) VALUES('Karnemelk', 300, '2025-09-25', 0.95)",
                                          @"INSERT OR IGNORE INTO Product(Name, Stock, Shelflife, Price) VALUES('Geitenkaas', 100, '2025-09-30', 7.98)",
                                          @"INSERT OR IGNORE INTO Product(Name, Stock, Shelflife, Price) VALUES('Croissant', 400, '2025-09-12', 2.19)",
                                          @"INSERT OR IGNORE INTO Product(Name, Stock, Shelflife, Price) VALUES('Frikandelbroodje', 0, '2025-12-31', 1.48)"];
            InsertMultipleWithTransaction(insertQueries);
            GetAll();
        }
        public List<Product> GetAll()
        {
            products.Clear();
            
            string productsQuery = "SELECT Id, Name, Stock, date(Shelflife), Price FROM Product";
            OpenConnection();
            using (SqliteCommand command = new(productsQuery, Connection))
            {
                SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    int stock = reader.GetInt32(2);
                    DateOnly shelflife = DateOnly.FromDateTime(reader.GetDateTime(3));
                    int price = reader.GetInt32(4);
                    products.Add(new(id, name, stock, shelflife, price));
                }
            }
            CloseConnection();
            return products;
            
        }

        public Product? Get(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public Product Add(Product item)
        {
            string addQuery = @"INSERT INTO Product(Name, Stock, ShelfLife, Price) VALUES(@Name, @Stock, @ShelfLife, @Price) RETURNING Id;";
            OpenConnection();
            using (SqliteCommand command = new(addQuery, Connection))
            {
                command.Parameters.AddWithValue("Name", item.Name);
                command.Parameters.AddWithValue("Stock", item.Stock);
                command.Parameters.AddWithValue("ShelfLife", item.ShelfLife);
                command.Parameters.AddWithValue("Price", item.Price);
                item.Id = Convert.ToInt32(command.ExecuteScalar());
            }
            CloseConnection();
            return item;
        }
        public Product? Delete(Product item)
        {
            throw new NotImplementedException();
        }

        public Product? Update(Product item)
        {
            Product? product = products.FirstOrDefault(p => p.Id == item.Id);
            if (product == null) return null;
            product.Id = item.Id;
            return product;
        }
    }
}
