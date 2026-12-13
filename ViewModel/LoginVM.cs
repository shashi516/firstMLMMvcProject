using System.ComponentModel.DataAnnotations;

namespace FirstMLMMVC.ViewModel
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Enter Login ID")]
        public string LoginId { get; set; }

        [Required(ErrorMessage = "Enter Password")]
        public string Password { get; set; }
    }
}
