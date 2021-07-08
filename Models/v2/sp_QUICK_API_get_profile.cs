using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_profile
    {
        public string ADDRESS { get; set; }
        public string ROOM { get; set; }
        public string EMAIL { get; set; }
        public string PHONE { get; set; }
        public string LOGIN { get; set; }
        public string FIO { get; set; }
        [Key]
        public int id { get; set; }
        public string TOKEN_ID { get; set; }
        public string PHOTO { get; set; }
        public DateTime? SDO { get; set; }
        public DateTime? SDU { get; set; }
        public int State_OprosID { get; set; }
    }


    public class sp_QUICK_API_get_profile_param
    {
        public string ID { get; set; }
    }

        public class Rootobject_sp_QUICK_API_get_profile
    {
        public ResultData_sp_QUICK_API_get_profile ResultData { get; set; }
    }

    public class ResultData_sp_QUICK_API_get_profile
    {

        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string ID { get; set; }
        public string FIO { get; set; }
        public string ADDRESS { get; set; }
        public string ROOM { get; set; }
        public string EMAIL { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string PHOTO { get; set; }
        public string LOGIN { get; set; }
        public string TOKENID { get; set; }
        public string STATE_OPROSID { get; set; } 
        public string Object_name { get; set; }
        public string Flatno { get; set; }
    }
}