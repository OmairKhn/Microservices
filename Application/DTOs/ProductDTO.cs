using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Products1.Application.DTOs
{

        public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }
        public int TotalCount { get; set; } // For pagination, if needed
    }
    public class AddProductDTO
        {
        
            [Required, StringLength(100)]
            public string Name { get; set; } = "";
            public string Brand { get; set; } = "";
            public string Model { get; set; } = "";
            public string Description { get; set; } = "";
            public string Specifications { get; set; } = "";

            [Range(0, double.MaxValue), Column(TypeName = "decimal(18,2)")]
            public decimal Price { get; set; } = 0;
        }
    public class UpdateProductDTO
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";
      
        public string Description { get; set; } = "";
       
    }

    public class ProductDTO
    {
     
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Description { get; set; } = "";
        public string Specifications { get; set; } = "";

        public decimal Price { get; set; } = 0;
    }
}

