using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Web.Controllers.Models
{
    public class Product
    {
        
            [Range(10, 1000)]
            public int ID { get; set; }

            [Required]
            public string Name { get; set; }
        
    }
}
