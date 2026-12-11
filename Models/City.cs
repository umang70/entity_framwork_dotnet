using System.ComponentModel.DataAnnotations;
namespace WebApplication1.Models
{
    public class City
    {
        [Key]
        public Guid cityId { get; set; }

        public string? cityName { get; set; }

    }
}
