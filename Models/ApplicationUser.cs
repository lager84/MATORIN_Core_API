using Microsoft.AspNetCore.Identity;

namespace MATORIN_Core_API.Models
{
    public class ApplicationUser : IdentityUser 
    {
        public string Password_deser { get; set; }
        public string SecondName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string TypeOrgName { get; set; }
        public string Picture { get; set; }
    }
}
