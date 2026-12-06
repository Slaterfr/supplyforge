using SupplyForge.App.DTOs;
namespace SupplyForge.App.Interfaces

{
    public interface ITelemetryService
    {
        Task<TelemetryDTO> GetLastlocation(Guid deviceId);
    }
}
