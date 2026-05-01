using StreamHub.Domain.Common;
using System.Collections.Generic;

namespace StreamHub.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public virtual ICollection<Channel> Channels { get; set; } = new List<Channel>();
    }
}
