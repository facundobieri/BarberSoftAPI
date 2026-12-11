using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Client
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;
    }
}
