using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models
{
    public class UsersExecApi
    {
        [Key]
        public int id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Type { get; set; }
    }
}
