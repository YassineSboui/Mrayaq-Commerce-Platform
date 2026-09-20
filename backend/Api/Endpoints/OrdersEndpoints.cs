using MRAYAQ.Application.Contracts;
using MRAYAQ.Domain.Models;

namespace MRAYAQ.Api.Endpoints;

public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/orders", async (CreateOrderRequest request, IOrderService service, CancellationToken cancellationToken) =>
        {
            var created = await service.CreateAsync(request, cancellationToken);
            return Results.Created($"/api/orders/{created.Id}", created);
        });

        // Both reads are admin-only. OrderDto carries CustomerName, Email, Phone, Address,
        // City and Notes, and /orders returns the latest 50 of them — it is the back
        // office's own list call, not a customer-facing lookup. Only POST /orders stays
        // open, because that is checkout: a shopper places an order without an account.
        //
        // These two were previously unauthenticated while PUT /orders/{id}/status was not,
        // so "16 endpoints, 7 behind JWT admin auth" was literally true while the endpoint
        // serving customer PII sat outside those seven.
        app.MapGet("/orders/{id:guid}", async (Guid id, IOrderService service, CancellationToken cancellationToken) =>
        {
            var order = await service.GetByIdAsync(id, cancellationToken);
            return order is null ? Results.NotFound() : Results.Ok(order);
        }).RequireAuthorization("Admin");

        app.MapGet("/orders", async (int? take, IOrderService service, CancellationToken cancellationToken) =>
        {
            var size = take is > 0 and <= 50 ? take.Value : 10;
            var orders = await service.GetLatestAsync(size, cancellationToken);
            return Results.Ok(orders);
        }).RequireAuthorization("Admin");

        app.MapPut("/orders/{id:guid}/status", async (Guid id, StatusUpdateRequest request, IOrderService service, CancellationToken cancellationToken) =>
        {
            var updated = await service.UpdateStatusAsync(id, request.Status, cancellationToken);
            return updated is null ? Results.NotFound() : Results.Ok(updated);
        }).RequireAuthorization("Admin");

        return app;
    }
}

public record StatusUpdateRequest(string Status);
