using MATORIN_Core_API.Models.v2;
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

    

    public class RD_sp_QUICK_API_auth : ResultData
    {

        public string TokenId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Photo { get; set; }

        public RD_sp_QUICK_API_auth(string ErrMsg, string ErrNo, string Result , string _TokenId , string _Name, string _Phone, string _Photo) : base(ErrMsg, ErrNo, Result)
        {
            TokenId = _TokenId;
            Name = _Name;
            Phone = _Phone;
            Photo = _Photo;
        }
    }
}