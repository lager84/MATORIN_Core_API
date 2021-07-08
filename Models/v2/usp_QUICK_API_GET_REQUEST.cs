using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_GET_REQUEST
    {
       
        public long ID { get; set; }
        public string TOKENID { get; set; }
        public string LOGIN { get; set; }
        public string GUID { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string OBJECT_ID { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string COMMENT { get; set; }
        public string FILES { get; set; }
        public DateTime? CRDATE { get; set; }
        public string PAYMENT_SUMM { get; set; }
        public string PAYED { get; set; }
        public string SUPPLIER { get; set; }
        public string SUPPLIER_ICON { get; set; }
        public string SHOP_ID { get; set; }
        public string COMMENTS { get; set; }
        public string CUSTOM { get; set; }
        public DateTime? WORKDATE { get; set; }
        public TimeSpan? WORKBEGIN { get; set; }
        public TimeSpan? WORKEND { get; set; }
        public string SUPPLIER_GUID { get; set; }
        
        [Key]
        public string SERVICE_GUID { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_COUNT { get; set; }
        public string SERVICE_END_COST { get; set; }
        public string SERVICE_PERCENT { get; set; }
        public string SERVICE_SHOP_ID { get; set; }
        public string SERVICE_COMMENT { get; set; }
        public string SERVICE_CUSTOM { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_ICON { get; set; }
        public bool? REQUEST_TYPE { get; set; }
        public string STATUS_NAME { get; set; }
        public string SERVICE_GROUP_GUID { get; set; }
        public string SERVICE_GROUP_NAME { get; set; }
        public int? CHILDS { get; set; }
        public string SYS_NALOG { get; set; }
        public string STAV_NALOG { get; set; }
        public string apple_pay_shopID { get; set; }
    }

    public class usp_QUICK_API_GET_REQUEST_param
    { 
    public string GUID { get; set; }
    }

    public class Rootobject_GET_REQUEST
    {
        public ResultData_GET_REQUEST ResultData { get; set; }
    }

    public class ResultData_GET_REQUEST
    {


        public string ID { get; set; }
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string SUPPLIER_ICON { get; set; }
        public string SHOP_ID { get; set; }
        public string STATUS_NAME { get; set; }
        public string tokenID { get; set; }
        public string login { get; set; }
       // public string LOGIN { get; set; }
        public string GUID { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string OBJECT_ID { get; set; }
        public string Entrance_Tex { get; set; }
        public string Floor_Tex { get; set; }
        public string SYS_NALOG { get; set; }
        public string STAV_NALOG { get; set; }
        public string APPLE_PAY_SHOPID { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string COMMENT { get; set; }
        public string FILES { get; set; }
        public string PAYMENT_SUMM { get; set; }
        public string PAYED { get; set; }
        public string SUPPLIER { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public string COMMENTS { get; set; }
        public string CUSTOM { get; set; }
        public string WORKDATE { get; set; }
        public string WORKBEGIN { get; set; }
        public string WORKEND { get; set; }
        public Resultdata_GET_REQUEST[] SUPPSERVICES { get; set; }
        

    }

    public class Resultdata_GET_REQUEST
    {

        public string SERVICE_GROUP_GUID { get; set; }
        public string SERVICE_GROUP_NAME { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_NOTES { get; set; }
        public string SERVICE_COST { get; set; }
        public string SERVICE_COUNT { get; set; }
        public string SERVICE_END_COST { get; set; }
        public string SERVICE_PERCENT { get; set; }
        public string SERVICE_SHOP_ID { get; set; }
        public string SERVICE_COMMENT { get; set; }
        public string SERVICE_ICON { get; set; }
        public string SERVICE_CUSTOM { get; set; }
        public string SERVICE_UNIT { get; set; }
        public MP_Service_Image[] IMAGES { get; set; }
        public string CHILDS { get; set; }
    }

   
}