using System.ComponentModel.DataAnnotations;

namespace CodeCraft.DTO
{
    public class CreateProjectRequestDTO
    {
        [Required(ErrorMessage = "Client name is required")]
        [MaxLength(150)]
        public string ClientName { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required")]
        [MaxLength(30)]
        public string Phone { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Project name is required")]
        [MaxLength(200)]
        public string ProjectName { get; set; } = null!;

        [Required(ErrorMessage = "Project description is required")]
        public string Description { get; set; } = null!;

        [Url(ErrorMessage = "Invalid reference link")]
        public string? ReferenceLink { get; set; }

        public string? Budget { get; set; }

        public string? Duration { get; set; }
    }
}
