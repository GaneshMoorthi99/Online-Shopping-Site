using Microsoft.AspNetCore.Mvc;
using NativeSpecial.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Identity.Client;

namespace NativeSpecial.Controllers
{
    public class HomeController : Controller
    {
        List<Items> items;
        //List<ProductSeller> productseller;

        public HomeController()
        {
            items = new List<Items>();
            items.Add(new Items { IDI = 1, ItemName = "Halwa", Price = 500, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 2, ItemName = "Jalebi", Price = 600, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 3, ItemName = "Kadalai Mittai", Price = 676, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 4, ItemName = "Laddu", Price = 799, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 5, ItemName = "Murukku", Price = 800, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 6, ItemName = "Palkova", Price = 900, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 7, ItemName = "Athirasam", Price = 400, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });
            items.Add(new Items { IDI = 8, ItemName = "Ravaladdu", Price = 450, Description = "It is made of Oil and Rice flour.", Image = "Kadalai Mittai.jpeg" });

            //productseller = new List<ProductSeller>();

            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 1,
            //        ItemName = "Halwa",
            //        Price = 500,
            //        Description = "It is made of ghee and sugar.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 1,
            //        Sellername = "Ganesh",
            //        Location = "Karur"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 2,
            //        ItemName = "Palkova",
            //        Price = 600,
            //        Description = "It is made of milk and sugar.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 2,
            //        Sellername = "Moorthi",
            //        Location = "Chennai"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 3,
            //        ItemName = "Murukku",
            //        Price = 450,
            //        Description = "It is made of Oil and Rice flour.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 3,
            //        Sellername = "Salamon",
            //        Location = "Manaparai"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 4,
            //        ItemName = "Jalebi",
            //        Price = 550,
            //        Description = "It is made of ghee,sugar and flour.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 4,
            //        Sellername = "Saru",
            //        Location = "Trichy"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 5,
            //        ItemName = "Ravaloddu",
            //        Price = 350,
            //        Description = "It is made of milk and sugar.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 5,
            //        Sellername = "Moorthi",
            //        Location = "Chennai"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 6,
            //        ItemName = "Kadalaimittai",
            //        Price = 605,
            //        Description = "It is made of milk and sugar.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 6,
            //        Sellername = "Ganesh",
            //        Location = "Selam"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 7,
            //        ItemName = "Athirasam",
            //        Price = 489,
            //        Description = "It is made of milk and sugar.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 7,
            //        Sellername = "Moorthi",
            //        Location = "Chennai"
            //    }
            //});
            //productseller.Add(new ProductSeller
            //{
            //    ItemInfo = new Items
            //    {
            //        IDI = 8,
            //        ItemName = "Laddu",
            //        Price = 959,
            //        Description = "It is made of milk and sugar.",
            //        Image = "Kadalai Mittai.jpeg"
            //    },
            //    SellerInfo = new Seller
            //    {
            //        IDI = 8,
            //        Sellername = "Saru",
            //        Location = "Trichy"
            //    }
            //});

        }
        public IActionResult Index()
        {

            //SqlConnection connection = new SqlConnection();
            //connection.ConnectionString = "Integrated Security = SSPI; Persist security Info = False; Initial Catalog = nativespecial; Data Source = DESKTOP-NJ9AP5R\\SQLEXPRESS; Encrypt = False";
            //connection.Open();
            //if (connection.State == ConnectionState.Open)
            //{
            //    Console.WriteLine("Connection Opened");
            //}
            //SqlCommand command = new SqlCommand();
            //command.CommandText = "select * from items";
            //command.Connection = connection;
            //SqlDataAdapter data = new SqlDataAdapter(command);
            //DataSet dataset = new DataSet();
            //data.Fill(dataset);

            return View(items);
        }
        public IActionResult Watchlist(int id)
        {

            Items item = new Items();
            item = items.Where(x => x.IDI == id).FirstOrDefault();
            return View(item);


            //ProductSeller product;
            //product = productseller.Where(x => x.ItemInfo.IDI == id).FirstOrDefault();
            //return View(product);

            //var Additem = productseller.Where(x => x.ItemInfo.IDI == id).FirstOrDefault();

            //return View(Additem);
        }
        public IActionResult AddProduct()
        {
            Items item = new Items();

            return View(item);
        }
        [HttpPost]
        public IActionResult SaveData(Items item)
        {
            try
            {
                if (item.Price < 0)
                {
                    ModelState.AddModelError("price", "Price should be greater than zero");
                }
                if (ModelState.IsValid)
                {
                    SqlConnection connection = new SqlConnection();
                    connection.ConnectionString = "Integrated Security = SSPI; Persist security Info = False; Initial Catalog = nativespecial; Data Source = DESKTOP-NJ9AP5R\\SQLEXPRESS; Encrypt = False";
                    connection.Open();
                    SqlCommand command = new SqlCommand();
                    command.CommandText = $"insert into items values('{item.ItemName}',{item.Price},'{item.Description}')";
                    command.Connection = connection;
                    int val = command.ExecuteNonQuery();
                }
            
            }
            catch (Exception ex)
            {
              
            }
            
            return View("AddProduct");
        }
        public IActionResult UpdateData(Items item)
        {
            return View("AddProduct");
        }
        public IActionResult DeleteData(Items item)
        {
            return View("AddProduct");
        }
    }
}
