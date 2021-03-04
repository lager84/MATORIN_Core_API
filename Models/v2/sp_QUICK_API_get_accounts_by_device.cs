using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{

    public class sp_QUICK_API_get_accounts_by_device_Result
    {
        [Key]
        public long id { get; set; }
        public string LOGIN { get; set; }
        public string PWD { get; set; }
        public string TOKEN_ID { get; set; }
        public string DEVICE_ID { get; set; }
        public DateTime? LAST_LOGIN { get; set; }
        public string CITY { get; set; }
        public string ADDRESS { get; set; }
    }

    public class sp_QUICK_API_get_accounts_by_device_params
    {
        [Required]
        public string device_id { get; set; }
    }

    public class Rootobject_get_accounts_by_device
    {
        public ResultData_get_accounts_by_device ResultData { get; set; }              
    }

    public class ResultData_get_accounts_by_device
    {
        public Resultdata_get_accounts_by_device[] ACCOUNTS { get; set; }
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }

    public class Resultdata_get_accounts_by_device
    {
       
        public string ID { get; set; }
        public string LOGIN { get; set; }
        public string TOKEN_ID { get; set; }
        public string DEVICE_ID { get; set; }
        public string CITY { get; set; }
        public string ADDRESS { get; set; }

    }
}