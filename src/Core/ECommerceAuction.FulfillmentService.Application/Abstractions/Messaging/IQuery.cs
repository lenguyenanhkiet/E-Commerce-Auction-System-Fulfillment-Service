using MediatR;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}

