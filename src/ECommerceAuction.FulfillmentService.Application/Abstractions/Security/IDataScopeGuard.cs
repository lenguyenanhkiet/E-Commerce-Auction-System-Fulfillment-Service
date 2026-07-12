using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Security
{
    public interface IDataScopeGuard
    {
        Guid ResolveSellerId();
        bool CanViewAllSellerData { get; }
        void EnsureSellerScope(Guid sellerId);
    }

}
