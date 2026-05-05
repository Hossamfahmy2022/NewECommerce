using ECommerce.Domain.Common;
using System.Collections.Generic;

namespace ECommerce.Domain.Catalog
{
    public class Product : SoftDeleteEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}