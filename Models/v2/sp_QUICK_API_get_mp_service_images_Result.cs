using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_mp_service_images_Result
    {
        [Key]
        public long id { get; set; }
        public string SRV_GUID { get; set; }
        public string IMAGE { get; set; }
        public string DESCRIPTION { get; set; }
        public string IMAGE_THUMB { get; set; }
    }

}
