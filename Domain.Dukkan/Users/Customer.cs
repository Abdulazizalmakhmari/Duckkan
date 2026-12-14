using Domain.Dukkan.Modeles;
using Domain.Dukkan.Modeles.OrderModeles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Dukkan.Users
{
    public class Customer : Baseclass
    {
        [Required(ErrorMessage = "Full Name is Required ")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is Requiered")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string? Address { get; set; }


        public ICollection<Order> Orders { get; set; }= new List<Order>();
    }
}
