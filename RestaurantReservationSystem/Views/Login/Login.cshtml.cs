using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace RestaurantReservationSystem.Views.Login
{
    public class LoginModel : PageModel
    {
        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
        //public void OnGet()
        //{
        //}
    }
}
