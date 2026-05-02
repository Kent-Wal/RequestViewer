using System.ComponentModel.DataAnnotations;

namespace RequestViewer.Models
{
    public class Request
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public string RequestDescription { get; set; } = string.Empty;

        [Required]
        public bool Status { get; set; }

        [Required]
        public DateTime TimeRequested { get; set; }
    }
}
