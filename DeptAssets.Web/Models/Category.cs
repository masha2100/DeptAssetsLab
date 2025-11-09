using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeptAssets.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = default!;

        public string? Description { get; set; }

        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
    }
}
