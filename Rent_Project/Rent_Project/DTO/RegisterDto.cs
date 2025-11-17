using System.ComponentModel.DataAnnotations;

namespace Rent_Project.DTO
{
    public class RegisterDto
    {
        [Required]
        public string username { get; set; }
         
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string email { get; set; }
        [Required]
        public string phone {  get; set; }
        [Required]
        public string password { get; set; }
        [Required]
        public string confirmPassword { get; set; }
        [Required]

       
        public string role { get; set; }//1-Admin  2-Landlord  3-Tenant

    }
}
