using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using NativeSpecial.Utility;

namespace NativeSpecial.Models
{
    public class Items
    {

        public int IDI { get; set; }

        public string ItemName { get; set; }

        [EmailAddress]
        [NoGmail(ErrorMessage = "Gmail addresse is wrong")]
        public string Gmail { get; set; }


        public int Price { get; set; }

        public string Description { get; set; }

        public string Image { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        public DateAndTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
