namespace VehicleApi.Models
{
    public class MakeDto
    {
        public int Make_ID { get; set; }
        public string Make_Name { get; set; }
    }

    public class VehicleTypeDto
    {
        public string VehicleTypeName { get; set; }
    }

    public class ModelDto
    {
        public string Model_Name { get; set; }
        public int Model_ID { get; set; }
        public string Make_Name { get; set; }
        public int Make_ID { get; set; }
    }
    

    public class ApiResponse<T>
    {
        public int Count { get; set; }
        public string Message { get; set; }
        public string SearchCriteria { get; set; }
        public List<T> Results { get; set; }
    }
}
