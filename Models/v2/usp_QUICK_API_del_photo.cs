using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_del_photo
    {
        [Key]
        public string ID { get; set; }
    }

    public class Rootobject_usp_QUICK_API_del_photo
    {
        public Resultdata_usp_QUICK_API_del_photo ResultData { get; set; }
    }

    public class Resultdata_usp_QUICK_API_del_photo
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }
}