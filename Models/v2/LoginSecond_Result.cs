using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class LoginSecond_Result
    {
        public string result { get; set; }
        public Nullable<int> objId { get; set; }
        public string C_Score { get; set; }
        public Nullable<int> ProjectId { get; set; }
        public string phone { get; set; }
        public Nullable<int> ID { get; set; }
        public string login { get; set; }
        public string EMAIL { get; set; }
        public string Flatno { get; set; }
        [Key]
        public string tokenId { get; set; }
        public string STATE_OPROSID { get; set; }
        public string ErrMsg { get; set; }
        public string Object_name { get; set; }
        public string ErrNo { get; set; }
        public string name { get; set; }
        public string photo { get; set; }
        public string DEVICE_ID { get; set; }
    }


    public class Rootobject_LoginSecond
    {
        public Resultdata_LoginSecond ResultData { get; set; }
    }

    public class Resultdata_LoginSecond
    {
        public string C_Score { get; set; }
        public string objId { get; set; }
        public string EMAIL { get; set; }
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Flatno { get; set; }
        public string ID { get; set; }
        public string Object_name { get; set; }
        public string Result { get; set; }
        public string login { get; set; }
        public string name { get; set; }
        public string phone { get; set; }
        public string photo { get; set; }
        public string tokenId { get; set; }
        public string ProjectId { get; set; }
        public string STATE_OPROSID { get; set; }
        public string device_id { get; set; }

    }

    public class Params_LoginSecond
    {
        [Required]
        public string sc { get; set; }
        [Required]
        public string pass { get; set; }
        public string device_id { get; set; }



    }
}