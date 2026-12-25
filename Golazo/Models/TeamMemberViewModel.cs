using System.ComponentModel.DataAnnotations;

namespace Golazo.Models
{
    public class TeamMemberViewModel
    {
        public int Id { get; set; }

        public int TeamId { get; set; }

        [Display(Name = "Team Name")]
        public string TeamName { get; set; }

        [Required(ErrorMessage = "Please select a member.")]
        [Display(Name = "Select Member")]
        public string MemberId { get; set; }
    }
}
