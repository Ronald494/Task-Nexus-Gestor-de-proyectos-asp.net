using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskNexus.Models
{
    public class Project
    {
        [Key]// Primary key
        public int ProjectId { get; set; }

        [Required (ErrorMessage = "The name is needed")]
        [Column(TypeName = "nvarchar(100)")]
        [Display(Name = "Name of the project")]
        public string? Name { get; set; }

        [DataType(DataType.Date)]// Date only, no time
        public DateTime DateUnique { get; set; } = DateTime.Now; // Default value set to current date

        [Range(1,5, ErrorMessage = "Should be 1 & 5")]
        public int Priority { get; set; }

        [Column(TypeName = "nvarchar (20)")]
        public string Status { get; set; } = "Not Started"; // Default value

    }
}
