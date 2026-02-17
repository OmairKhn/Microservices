using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Products1.Infrastucture.Data.Model
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Description { get; set; } = "";
        public string Specifications { get; set; } = "";

        [Range(0, double.MaxValue), Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;
    }
}
