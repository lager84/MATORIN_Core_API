using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class usp_Insert_Tinkoff_Pay_Request
    {
        [Key]
        public long ID { get; set; }
    }

    public class Insert_Tinkoff_param
    {
        public string Success { get; set; }
        public string ErrorCode { get; set; }
        public string TerminalKey { get; set; }
        public string Status { get; set; }
        public string PaymentId { get; set; }
        public string OrderId { get; set; }
        public string Amount { get; set; }
        public string PaymentURL { get; set; }
        public string tokenID { get; set; }
        public string f_amount { get; set; }
        public string e_amount { get; set; }
        public string req_id { get; set; }
        public string obj { get; set; }
        public string login { get; set; }
        public string msg { get; set; }
        public string details { get; set; }
        public string shop_id { get; set; }
        public string pay_guid { get; set; }
    }
}