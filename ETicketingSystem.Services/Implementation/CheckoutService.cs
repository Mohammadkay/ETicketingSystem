using System.Data;
using ETicketingSystem.Domain.Entities;
using ETicketingSystem.Repository.Interfaces;
using ETicketingSystem.Services.Interfaces;
using ETicketingSystem.Services.Payments;
using ETicketingSystem.Shared.Model.Constants;
using ETicketingSystem.Shared.Model.DTOs;
using ETicketingSystem.Shared.Model.Enums;
using Microsoft.EntityFrameworkCore;
using ETicketTransaction = ETicketingSystem.Domain.Entities.Transaction;

namespace ETicketingSystem.Services.Implementation;

public class CheckoutService : ICheckoutService
{
    private const int MaxConcurrencyRetries = 3;
    private readonly IUnitOfWork _unitOfWork;
    private readonly PaymentHandlerResolver _paymentHandlerResolver;

    public CheckoutService(IUnitOfWork unitOfWork, PaymentHandlerResolver paymentHandlerResolver)
    {
        _unitOfWork = unitOfWork;
        _paymentHandlerResolver = paymentHandlerResolver;
    }

    public async Task<CheckoutResultDto> ProcessCheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken = default)
    {
        var validationFailure = ValidateRequest(request);
        if (validationFailure is not null)
        {
            return validationFailure;
        }

        for (var attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var ticket = await _unitOfWork.Tickets.GetActiveTicketByIdAsync(request.TicketId, cancellationToken);
                if (ticket is null)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Fail(404, "Ticket was not found.");
                }

                if (ticket.QuotaRemaining < request.Quantity)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Fail(400, "Not enough ticket quota remaining.");
                }

                var totalAmount = ticket.Price * request.Quantity;
                ApplyQuota(ticket, request.Quantity);

                var order = BuildOrder(ticket, request.Quantity, totalAmount);
                await _unitOfWork.Orders.AddAsync(order, cancellationToken);

                var paymentHandler = _paymentHandlerResolver.Resolve(request.PaymentMethod);
                var paymentResult = await paymentHandler.ProcessAsync(cancellationToken);
                var paymentTransaction = BuildTransaction(order.Id, request.PaymentMethod, paymentResult);
                await _unitOfWork.Transactions.AddAsync(paymentTransaction, cancellationToken);

                if (paymentResult.IsSuccess)
                {
                    MarkOrderPaid(order);
                    await _unitOfWork.LedgerEntries.AddRangeAsync(
                        BuildLedgerEntries(paymentTransaction.Id, totalAmount),
                        cancellationToken);
                }
                else
                {
                    MarkOrderFailed(order);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return BuildSuccess(order, paymentTransaction, totalAmount);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(cancellationToken);
                _unitOfWork.ClearChangeTracker();

                if (attempt == MaxConcurrencyRetries)
                {
                    return Fail(409, "Checkout failed after concurrency retries. Please try again.");
                }
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                return Fail(500, "Checkout failed due to an unexpected error.");
            }
        }

        return Fail(500, "Checkout failed due to an unexpected error.");
    }

    private static CheckoutResultDto? ValidateRequest(CheckoutRequestDto request)
    {
        if (request.Quantity <= 0)
        {
            return Fail(400, "Quantity must be greater than zero.");
        }

        return null;
    }

    private static void ApplyQuota(Ticket ticket, int quantity)
    {
        ticket.QuotaRemaining -= quantity;
        ticket.UpdatedAt = DateTime.UtcNow;
    }

    private static Order BuildOrder(Ticket ticket, int quantity, decimal totalAmount)
    {
        return new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..28],
            TicketId = ticket.Id,
            Quantity = quantity,
            UnitPrice = ticket.Price,
            TotalAmount = totalAmount,
            Status = OrderStatusEnum.PendingPayment,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static ETicketTransaction BuildTransaction(
        Guid orderId,
        PaymentMethodEnum paymentMethod,
        PaymentResultDto paymentResult)
    {
        return new ETicketTransaction
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            PaymentMethod = paymentMethod,
            Status = paymentResult.IsSuccess ? TransactionStatusEnum.Success : TransactionStatusEnum.Failed,
            GatewayReference = paymentResult.Reference,
            RequestedAt = DateTime.UtcNow,
            CompletedAt = paymentResult.CompletedAt
        };
    }

    private static void MarkOrderPaid(Order order)
    {
        order.Status = OrderStatusEnum.Paid;
        order.UpdatedAt = DateTime.UtcNow;
    }

    private static void MarkOrderFailed(Order order)
    {
        order.Status = OrderStatusEnum.Failed;
        order.UpdatedAt = DateTime.UtcNow;
    }

    private static IEnumerable<LedgerEntry> BuildLedgerEntries(Guid transactionId, decimal amount)
    {
        var timestamp = DateTime.UtcNow;

        return
        [
            new LedgerEntry
            {
                Id = Guid.NewGuid(),
                TransactionId = transactionId,
                EntryType = LedgerEntryTypeEnum.Debit,
                AccountCode = LedgerAccounts.Cash,
                Amount = amount,
                EntryTimestamp = timestamp
            },
            new LedgerEntry
            {
                Id = Guid.NewGuid(),
                TransactionId = transactionId,
                EntryType = LedgerEntryTypeEnum.Credit,
                AccountCode = LedgerAccounts.TicketRevenue,
                Amount = amount,
                EntryTimestamp = timestamp
            }
        ];
    }

    private static CheckoutResultDto BuildSuccess(Order order, ETicketTransaction paymentTransaction, decimal totalAmount)
    {
        return new CheckoutResultDto
        {
            Success = true,
            Response = new CheckoutResponseDto
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber ?? string.Empty,
                TransactionId = paymentTransaction.Id,
                PaymentReference = paymentTransaction.GatewayReference ?? string.Empty,
                Status = paymentTransaction.Status.ToString(),
                TotalAmount = totalAmount,
                Timestamp = paymentTransaction.CompletedAt ?? DateTime.UtcNow
            }
        };
    }

    private static CheckoutResultDto Fail(int statusCode, string error)
    {
        return new CheckoutResultDto
        {
            Success = false,
            StatusCode = statusCode,
            Error = error
        };
    }
}
