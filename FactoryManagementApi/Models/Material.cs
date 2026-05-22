namespace FactoryManagementApi.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Stock { get; set; }
        public string Status { get; set; } // OK hoặc NG
    }
}