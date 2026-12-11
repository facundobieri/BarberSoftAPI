using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Service
    {
        public int Id { get; set; }

        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int DurationInMinutes { get; set; }

        public bool IsActive { get; set; }
    }
}
