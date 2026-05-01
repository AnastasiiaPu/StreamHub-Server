using StreamHub.Domain.Common;
using StreamHub.Domain.Enums;
using System;

namespace StreamHub.Domain.Entities
{
    public class Subscription : BaseEntity
    {
        public Guid UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public SubscriptionType PlanType { get; set; } = SubscriptionType.Basic;

        public virtual User User { get; set; } = null!;

        public bool IsActive => DateTime.UtcNow >= StartDate && DateTime.UtcNow <= EndDate;
    }
}
