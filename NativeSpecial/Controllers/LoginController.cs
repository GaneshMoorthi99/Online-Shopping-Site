using Microsoft.AspNetCore.Mvc;
using NativeSpecial.Models;
using Microsoft.Data.SqlClient;

namespace NativeSpecial.Controllers
{
    public class LoginController : Controller
    {

        [HttpGet]
        public IActionResult Register()
        {
            //return View();

            Register register = new Register();

            return View(register);
        }

        [HttpPost]
        public IActionResult DataSave(Register register)
        {
            if(ModelState.IsValid)
            {
                SqlConnection connection = new SqlConnection();
                connection.ConnectionString = "Integrated Security = SSPI; Persist security Info = False; Initial Catalog = nativespecial; Data Source = DESKTOP-NJ9AP5R\\SQLEXPRESS; Encrypt = False";
                connection.Open();
                SqlCommand command = new SqlCommand();
                command.CommandText = $"insert into userinfo values(@Name,@Gmail,@Phoneno,@Password)";
                command.Connection = connection;
                command.Parameters.AddWithValue("@Name", register.Name);
                command.Parameters.AddWithValue("@Gmail", register.Gmail);
                command.Parameters.AddWithValue("@PhoneNo", register.PhoneNo);
                command.Parameters.AddWithValue("@Password", register.Password);
                int val = command.ExecuteNonQuery();

                return RedirectToAction("Loginpage", "Login");
            }
           
            return View("Register");
        }
        public IActionResult Loginpage()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Loginpage(Register register)
        {
            SqlConnection connection = new SqlConnection();
            connection.ConnectionString = "Integrated Security = SSPI; Persist security Info = False; Initial Catalog = nativespecial; Data Source = DESKTOP-NJ9AP5R\\SQLEXPRESS; Encrypt = False";
            connection.Open();
            SqlCommand command = new SqlCommand();
            command.CommandText = $"SELECT COUNT(*) FROM userinfo WHERE Gmail=@Gmail AND Password=@Password";
            command.Connection = connection;
            command.Parameters.AddWithValue("@Gmail", register.Gmail);
            command.Parameters.AddWithValue("@Password", register.Password);
            int count =(int) command.ExecuteScalar();
            if(count > 0)
            {
                return RedirectToAction("Edit", "Login",new{ Gmail = register.Gmail});
            }
            return View();
        }
        public IActionResult Edit()
        {
            return View();
        }
        public IActionResult Edit(string gmail)
        {
            Register register = new Register();
            SqlConnection connection = new SqlConnection();
            connection.ConnectionString = "Integrated Security = SSPI; Persist security Info = False; Initial Catalog = nativespecial; Data Source = DESKTOP-NJ9AP5R\\SQLEXPRESS; Encrypt = False";
            connection.Open();
            SqlCommand command = new SqlCommand();
            command.CommandText = $"SELECT * FROM userinfo WHERE Gmail=@Gmail";
            command.Connection = connection;
            command.Parameters.AddWithValue("@Gmail", gmail);
            SqlDataReader reader = command.ExecuteReader();

            if(reader.Read())
            {
                register.Name = reader["Name"].ToString();
                register.Gmail = reader["Gmail"].ToString();
                register.PhoneNo = reader["PhoneNo"].ToString();
                register.Password = reader["Password"].ToString();
            }
            return View(register);
        }
    }
}

