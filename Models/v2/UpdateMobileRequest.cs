using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class UpdateMobileRequest
    {
        [Key]
        public string REQ_GUID { get; set; }
    }
}