using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;


namespace Products_crud_usingADO.NET.Models
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly string connectionString = "server=ENCDAPHYDLT0083;database=ProductsDataBase;Integrated Security=True;TrustServerCertificate=True;";


            

        public List<Product> GetAll()
        {
            var products = new List<Product>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ID = (int)reader["ID"],
                        Name = reader["Name"].ToString(),
                        Price = Convert.ToDouble(reader["Price"])
                    });
                }
            }
            return products;
        }

        public Product GetById(int id)
        {
            Product product = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    product = new Product
                    {
                        ID = (int)reader["ID"],
                        Name = reader["Name"].ToString(),
                        Price = Convert.ToDouble(reader["Price"])
                    };
                }
            }
            return product;
        }

        public void Add(Product item)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Products (Name, Price) VALUES (@name, @price)", con);
                cmd.Parameters.AddWithValue("@name", item.Name);
                cmd.Parameters.AddWithValue("@price", item.Price);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Product item)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Products SET Name=@name, Price=@price WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@id", item.ID);
                cmd.Parameters.AddWithValue("@name", item.Name);
                cmd.Parameters.AddWithValue("@price", item.Price);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
