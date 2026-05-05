using ECommerce.Domain.Common;
using System.Collections.Generic;

namespace ECommerce.Domain.Catalog
{
    public class Category : SoftDeleteEntity
    {
        public string Name { get; set; } = null!;
        public Guid? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }
        public ICollection<Category> Children { get; set; } = new List<Category>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}