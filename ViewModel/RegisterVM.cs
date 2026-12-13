using System.ComponentModel.DataAnnotations;

namespace FirstMLMMVC.ViewModel
{
    public class RegisterVM
    {
        public long? IntroRegNo { get; set; }
        [Required(ErrorMessage = "Enter Sponsor ID")]
        public string SponsorId { get; set; }
        public string? SponsorName { get; set; }
        public string? IntroSide { get; set; } = "L";
        [Required(ErrorMessage ="Enter Name")]
        public string FName { get; set; }
        public string? LName { get; set; }
        public string? Mobile { get; set; }
        [Required(ErrorMessage = "Enter Email")]
        public string Email { get; set; }
        public string LoginId { get; set; } = "###";
        [Required(ErrorMessage = "Enter Password")]
        public string Pass { get; set; }
        public string? Address { get; set; }
        public string? PrivateKey { get; set; }
        public int? Cid { get; set; }
    }
}
