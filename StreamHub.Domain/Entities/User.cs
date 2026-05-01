using StreamHub.Domain.Common;
using StreamHub.Domain.Enums;
using System.Collections.Generic;

namespace StreamHub.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public bool EmailConfirmed { get; set; } = false;
        public string? ConfirmationToken { get; set; }
        public DateTime? TokenExpiry { get; set; }

        public virtual ICollection<Channel> FavoriteChannels { get; set; } = new List<Channel>();
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
