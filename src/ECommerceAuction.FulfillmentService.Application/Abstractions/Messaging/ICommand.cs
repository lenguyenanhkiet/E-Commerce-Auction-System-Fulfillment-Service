using MediatR;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;

public interface ICommand<out TResponse> : IRequest<TResponse>
{
}

