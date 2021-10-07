using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_supp_shopID
    {
        [Key]
        public string SHOP_ID { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal FEE { get; set; }
    }

    public class sp_QUICK_API_get_supp_shopID_param
    {
            public string tokenID { get; set; } 
            public string supp_guid { get; set; } 
            public string e_amount { get; set; } 
            public string req_quid { get; set; } 
            public string obj { get; set; } 
            public string login { get; set; } 
            public string pay_guid { get; set; } 
            //public string PAY_GUID { get; set; }
    }

    public class Rootobject_get_supp_shopID
    {
        public ResultData_get_supp_shopID ResultData { get; set; }

    }

    public class ResultData_get_supp_shopID
    {

        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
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
}