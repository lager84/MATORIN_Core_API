using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_auth_Result
    {
        [Key]
        public string tokenID { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string result { get; set; }
        public string errNo { get; set; }
        public string errMsg { get; set; }
        public string PHOTO { get; set; }
    }

    public class sp_QUICK_API_auth_param
    {
       public string log { get; set; }
       public string pass { get; set; }
       public string device_id { get; set; }
    }

    public class Rootobject_sp_QUICK_API_auth
    {
        public Resultdata_sp_QUICK_API_auth ResultData { get; set; }
    }

    public class Resultdata_sp_QUICK_API_auth
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string TokenId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Photo { get; set; }
    }
}