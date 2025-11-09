using System;
using System.ComponentModel.DataAnnotations;

namespace DeptAssets.Web.Models
{
    public enum EquipmentStatus { InStock, InUse, UnderRepair, Decommissioned }

    public class Equipment
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = default!;

        [Required, StringLength(50)]
        public string InventoryNumber { get; set; } = default!;

        public EquipmentStatus Status { get; set; }

        public DateTime PurchasedAt { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public int LocationId { get; set; }
        public Location Location { get; set; } = default!;
    }
}
