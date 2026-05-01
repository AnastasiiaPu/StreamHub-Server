using StreamHub.Domain.Common;
using System;
using System.Collections.Generic;

namespace StreamHub.Domain.Entities
{
    public class Channel : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public bool IsPremium { get; set; }
        public string StreamUrl { get; set; } = string.Empty;

        public virtual Category Category { get; set; } = null!;
        public virtual ICollection<User> FavoritedByUsers { get; set; } = new List<User>();
    }
}
