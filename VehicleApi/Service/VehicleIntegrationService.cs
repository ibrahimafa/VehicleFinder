

using VehicleApi.Models;

namespace VehicleApi.Service
{
    public class VehicleIntegrationService: IVehicleIntegrationService
    {
        private readonly HttpClient _httpClient;

        public VehicleIntegrationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<MakeDto>> GetAllMakesAsync()
        {
            var url = "https://vpic.nhtsa.dot.gov/api/vehicles/getallmakes?format=json";
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<MakeDto>>(url);
            return response?.Results ?? Enumerable.Empty<MakeDto>();
        }

        public async Task<IEnumerable<VehicleTypeDto>> GetVehicleTypesForMakeIdAsync(int makeId)
        {
            var url = $"https://vpic.nhtsa.dot.gov/api/vehicles/GetVehicleTypesForMakeId/{makeId}?format=json";
            var response = await _httpClient.GetFromJsonAsync<ApiResponse<VehicleTypeDto>>(url);
            return response?.Results?.Select(x => new VehicleTypeDto
            {
                VehicleTypeName = x.VehicleTypeName
            }) ?? Enumerable.Empty<VehicleTypeDto>();
        }


        public async Task<IEnumerable<ModelDto>> GetModelsForMakeIdYearAsync(int makeId, int year)
        {
            var url = $"https://vpic.nhtsa.dot.gov/api/vehicles/GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{year}?format=json";

            var response = await _httpClient.GetFromJsonAsync<ApiResponse<ModelDto>>(url);

            return response?.Results ?? Enumerable.Empty<ModelDto>();
        }


    }
}
