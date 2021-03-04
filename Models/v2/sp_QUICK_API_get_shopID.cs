using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_shopID
    {
        [Key]
        public string SHOP_ID { get; set; }
    }

    public class sp_QUICK_API_get_shopID_param
    {
        public string tokenID { get; set; }
        public string f_amount { get; set; }
        public string e_amount { get; set; }
        public string req_id { get; set; }
        public string obj { get; set; }
        public string login { get; set; }
        public string pay_guid { get; set; }
       
    }

    public class Rootobject_sp_QUICK_API_get_shopID
    {
        public ResultData_get_shopID ResultData { get; set; }
    }

    public class ResultData_get_shopID
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public string URL { get; set; }
        public string msg { get; set; }
        public string details { get; set; }
        public string Success { get; set; }
        public string ErrorCode { get; set; }
        public string TerminalKey { get; set; }
        public string Status { get; set; }
        public string PaymentId { get; set; }
        public string OrderId { get; set; }
        public string Amount { get; set; }
        public string PaymentURL { get; set; }
    }

    public class Tinkoff_json
    {
        public string TerminalKey { get; set; }
        public string Amount { get; set; }
        public string OrderId { get; set; }
        public Shops[] Shops { get; set; }
    }

    public class Shops
    {
        public string ShopCode { get; set; }
        public string Amount { get; set; }
        public string Fee { get; set; }
        public string Name { get; set; }
    }

    public class Tinkoff_respose
    {
        public bool Success { get; set; }
        public string ErrorCode { get; set; }
        public string TerminalKey { get; set; }
        public string Status { get; set; }
        public string PaymentId { get; set; }
        public string OrderId { get; set; }
        public string Amount { get; set; }
        public string PaymentURL { get; set; }
        public string Message { get; set; }
        public string Details { get; set; }
    }

    
}