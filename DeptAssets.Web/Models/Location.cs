using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeptAssets.Web.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = default!;

        public string? Building { get; set; }
        public string? Floor { get; set; }

        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
    }
}
