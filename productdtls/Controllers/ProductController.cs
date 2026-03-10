using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using productdtls.Models;
using System.Data;

namespace productdtls.Controllers
{
    public class ProductController : Controller
    {
        private readonly string con;
        private readonly IConfiguration _configuration;

        public ProductController(IConfiguration configuration)
        {
          
            _configuration = configuration;
            con = configuration.GetConnectionString("DefaultConnection");
        }
        public IActionResult Index()
        {
            List<Product> list = new List<Product>();
            SqlConnection connection = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand(
        "SELECT * FROM Products WHERE StockQty < 20", connection);
            connection.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Product
                {
                    ProductID = (int)dr["ProductID"],
                    ProductName = dr["ProductName"].ToString(),
                    Category = dr["Category"].ToString(),
                    UnitPrice = (decimal)dr["UnitPrice"],
                    StockQty = (int)dr["StockQty"],
                    Supplier = dr["Supplier"].ToString()
                });
            }

            connection.Close();

            return View(list);
        }
        public IActionResult UpdatePage()
        {
            List<Product> list = new List<Product>();

            using (SqlConnection con = new SqlConnection(
    _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Products", con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = (int)dr["ProductID"],
                        ProductName = dr["ProductName"].ToString(),
                        Category = dr["Category"].ToString(),
                        UnitPrice = (decimal)dr["UnitPrice"],
                        StockQty = (int)dr["StockQty"],
                        Supplier = dr["Supplier"].ToString()
                    });
                }
            }

            return View(list);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult UpdateStock(int id, int qty)
    {
        using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
        {
            SqlCommand cmd = new SqlCommand("UpdateStockQty", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductID", id);
            cmd.Parameters.AddWithValue("@NewQty", qty);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

            
            return RedirectToAction("Index");
    }
}
}
