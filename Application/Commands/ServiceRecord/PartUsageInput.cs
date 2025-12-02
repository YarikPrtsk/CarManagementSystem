namespace Application.Commands.ServiceRecord
{
    public record PartUsageInput(
            Guid PartId,
            int QuantityUsed);
}