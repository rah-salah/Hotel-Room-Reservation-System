using HRRS.Core.DTOs;
using HRRS.Core.Entities;

namespace HRRS.Core.Interfaces;

public interface IPaymentService
{
    Task<Payment> RecordAsync(
        RecordPaymentRequest request,
        CancellationToken cancellationToken = default);

    Task<PaymentBalanceResponseDto> GetBalanceAsync(
        int reservationId,
        CancellationToken cancellationToken = default);
}
