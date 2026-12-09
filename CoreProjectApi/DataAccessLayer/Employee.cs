using System.ComponentModel.DataAnnotations;

namespace CoreProjectApi.DataAccessLayer
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
