using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Security
{
    public interface IServiceTokenProvider
    {
        Task<string> GetAccessTokenAsync(
            string audience,
            string scope,
            CancellationToken cancellationToken);
    }

}
