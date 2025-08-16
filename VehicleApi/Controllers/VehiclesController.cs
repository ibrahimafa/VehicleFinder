using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VehicleApi.Models;
using VehicleApi.Service;

namespace VehicleApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleIntegrationService _vehicleService;

        public VehiclesController(IVehicleIntegrationService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpGet("makes")]
        public async Task<IEnumerable<MakeDto>> GetAllMakes()
        {
            return await _vehicleService.GetAllMakesAsync();
        }


        [HttpGet("types/{makeId}")]
        public async Task<IEnumerable<VehicleTypeDto>> GetVehicleTypes(int makeId)
        {
            return await _vehicleService.GetVehicleTypesForMakeIdAsync(makeId);
        }

        [HttpGet("models/{makeId}/{year}")]
        public async Task<IEnumerable<ModelDto>> GetModels(int makeId, int year)
        {
            return await _vehicleService.GetModelsForMakeIdYearAsync(makeId, year);

        }
    }
}
