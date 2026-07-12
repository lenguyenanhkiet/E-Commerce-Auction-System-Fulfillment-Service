using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class SkuLogisticsProfile
    {
        private SkuLogisticsProfile() { }

        public Guid SkuId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public decimal WeightGrams { get; private set; }
        public decimal LengthCm { get; private set; }
        public decimal WidthCm { get; private set; }
        public decimal HeightCm { get; private set; }
        public string? PackageType { get; private set; }
        public bool IsFragile { get; private set; }
        public bool RequiresSpecialHandling { get; private set; }
        public LogisticsProfileStatus Status { get; private set; } = LogisticsProfileStatus.ACTIVE;
        public long ProfileVersion { get; private set; } = 1;
        public LogisticsProfileSourceType SourceType { get; private set; } = LogisticsProfileSourceType.INTAKE;
        public Guid? UpdatedBy { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
