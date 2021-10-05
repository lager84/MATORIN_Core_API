using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{

    public class sp_QUICK_API_get_accounts_by_device_Result1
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
        public string ADDRESS2 { get; set; }
        public string ROOM { get; set; }
        public string EMAIL { get; set; }
        public string PHONE { get; set; }
        public string LOGIN2 { get; set; }
        public string FIO { get; set; }
        public long id2 { get; set; }
        public string TOKEN_ID2 { get; set; }
        public string PHOTO { get; set; }
        public string SDO { get; set; }
        public string SDU { get; set; }
        public string State_OprosID { get; set; }
        public int fLast { get; set; }
        public string typeLS { get; set; }
        public string APIurl { get; set; }
        public string OprosUrl { get; set; }
    }

    public class sp_QUICK_API_get_accounts_by_device_params1
    {
        [Required]
        public string device_id { get; set; }
    }

    public class Rootobject_get_accounts_by_device1
    {
        public ResultData_get_accounts_by_device1 ResultData { get; set; }              
    }

    public class ResultData_get_accounts_by_device1
    {
        public Resultdata_get_accounts_by_device1[] ACCOUNTS { get; set; }
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }

    public class Resultdata_get_accounts_by_device1
    {
       
        public string ID { get; set; }
        public string LOGIN { get; set; }
        public string TOKEN_ID { get; set; }
        public string DEVICE_ID { get; set; }
        public string CITY { get; set; }
        public string ADDRESS { get; set; }
        public string ID2 { get; set; }
        public string LOGIN2 { get; set; }
        public string ADDRESS2 { get; set; }
        public string TOKENID { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string PHOTO { get; set; }
        public string FIO { get; set; }
        public string EMAIL { get; set; }
        public string ROOM { get; set; }
        public string Object_name { get; set; }
        public string Flatno { get; set; }
        public string STATE_OPROSID { get; set; }
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public int fLast { get; set; }
        public string typeLS { get; set; }
        public string APIurl { get; set; }
        public string OprosUrl { get; set; }
    }
}