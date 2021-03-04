using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_Get_accural_payments
    {
        public string LS { get; set; }
        public string ADDRESS { get; set; }
        public string MONTH { get; set; }
        public string SERVICE { get; set; }
        public decimal? VOLUME { get; set; }
        public string UNITS { get; set; }
        public decimal? TARIFF { get; set; }
        public decimal? ONBEGIN { get; set; }
        public decimal? CONSTANT { get; set; }
        public decimal? LGOTA { get; set; }
        public decimal? RECALC { get; set; }
        public decimal? OVERALL { get; set; }
        public decimal? PAYMENTS { get; set; }
        public string PAYDATE { get; set; }
        public decimal? SALDO { get; set; }
        public decimal? ONEND { get; set; }
        public long id { get; set; }
        public string LOAD_GUID { get; set; }
        public DateTime? LOAD_DATE { get; set; }
        public string PAYED { get; set; }
        [Key]
        public string PAY_GUID { get; set; }
        public string MASTER_SERVICE { get; set; }
        public string PERCENT { get; set; }
        public string SYS_NALOG { get; set; }
        public string STAV_NALOG { get; set; }
        public string apple_pay_shopID { get; set; }
        public string SHOP_ID { get; set; }
        public int MonthN { get; set; }
        public string INFO_TEXT { get; set; }
        public string AFERT_TEXT { get; set; }
        public string APPLE_PAY_INFO { get; set; }
    }

    public class sp_QUICK_API_Get_accural_payments_param
    {
            public string id { get; set; } 
            public string login { get; set; } 
            public string month { get; set; } 
            public string type { get; set; }
    }

    public class Rootobject_sp_QUICK_API_Get_accural_payments
    {
        public ResultData_Get_accural_payments ResultData { get; set; }
    }

    public class ResultData_Get_accural_payments
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public Resultdata_sp_QUICK_API_Get_accural_payments[] RECORDS { get; set; }
        public string Result { get; set; }
    }

    public class Resultdata_sp_QUICK_API_Get_accural_payments
    {
        
        public string ID { get; set; }        
        public string LS { get; set; }       
        public string ADDRESS { get; set; }       
        public string MONTH { get; set; }        
        public string SERVICE { get; set; }        
        public string VOLUME { get; set; }       
        public string UNITS { get; set; }        
        public string TARIFF { get; set; }       
        public string ONBEGIN { get; set; }        
        public string CONSTANT { get; set; }       
        public string LGOTA { get; set; }       
        public string RECALC { get; set; }       
        public string OVERALL { get; set; }       
        public string PAYMENTS { get; set; }        
        public string PAYDATE { get; set; }       
        public string SALDO { get; set; }       
        public string ONEND { get; set; }        
        public string LOAD_GUID { get; set; }        
        public string PERCENT { get; set; }        
        public string MASTER_SERVICE { get; set; }        
        public string PAYED { get; set; }        
        public string PAY_GUID { get; set; }       
        public string SYS_NALOG { get; set; }        
        public string STAV_NALOG { get; set; }        
        public string APPLE_PAY_SHOPID { get; set; }        
        public string APPLE_PAY_INFO { get; set; }        
        public string SHOP_ID { get; set; }        
        public string INFO_TEXT { get; set; }       
        public string AFERT_TEXT { get; set; }
    }
}