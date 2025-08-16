using VehicleApi.Models;

namespace VehicleApi.Service
{
    public interface IVehicleIntegrationService
    {
        Task<IEnumerable<MakeDto>> GetAllMakesAsync();
        Task<IEnumerable<VehicleTypeDto>> GetVehicleTypesForMakeIdAsync(int makeId);
        Task<IEnumerable<ModelDto>> GetModelsForMakeIdYearAsync(int makeId, int year);
    }
}

