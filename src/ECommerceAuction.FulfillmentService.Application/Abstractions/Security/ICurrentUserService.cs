using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Security
{
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        Guid UserId { get; }
        IReadOnlySet<string> Roles { get; }
        IReadOnlySet<string> Privileges { get; }
        bool IsInRole(string role);
        bool HasPrivilege(string privilege);
    }

}
