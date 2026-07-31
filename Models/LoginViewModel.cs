
using System.ComponentModel.DataAnnotations;


namespace ModelBindingDemo.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Username is required.")]
        [StringLength(30, MinimumLength =3,ErrorMessage ="Username must be between 3 and 30 characters.")]
        [Display(Name ="Username")]

        public string Username { get; set; }  = string.Empty;

        [Required(ErrorMessage ="Password is required.")]
        [MinLength(6,ErrorMessage ="Password must be at least 6 character long.")]

        [DataType(DataType.Password)]
        [Display(Name = "Password")]

        public string Password { get; set; }= string.Empty;
    }
}
