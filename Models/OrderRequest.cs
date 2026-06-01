using System;
using System.ComponentModel.DataAnnotations;

namespace RCBakeryFullStack.Models
{
    public class OrderRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        [Required]
        public string CustomerEmail { get; set; }

        public string OrderType { get; set; }
        public string OrderDetails { get; set; }
        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}
