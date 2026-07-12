using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Security;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Security
{
    public sealed class CatalogServiceTokenHandler(IServiceTokenProvider tokenProvider)
        : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string token = await tokenProvider.GetAccessTokenAsync(
                audience: "catalog-service",
                scope: FulfillmentServiceScopes.CatalogFulfillmentRead,
                cancellationToken);

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return await base.SendAsync(request, cancellationToken);
        }
    }

}
