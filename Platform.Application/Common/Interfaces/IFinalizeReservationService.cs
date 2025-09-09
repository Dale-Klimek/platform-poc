namespace Platform.Application.Common.Interfaces;

public interface IFinalizeReservationService
{
    Task FinalizeReservation(Guid operationId, CancellationToken cancellationToken = default);
}