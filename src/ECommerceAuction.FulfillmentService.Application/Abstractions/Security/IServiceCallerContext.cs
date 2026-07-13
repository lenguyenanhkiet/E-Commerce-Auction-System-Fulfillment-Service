using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Security
{
    public interface IServiceCallerContext
    {
        bool IsServiceToken { get; }
        string ClientId { get; }
        IReadOnlySet<string> Scopes { get; }
        bool HasScope(string scope);
    }

}
