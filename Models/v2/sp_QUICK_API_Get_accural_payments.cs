using MATORIN_Core_API.Models.v2;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_Get_accural_payments
    {
        public string LS { get; set; }
        public string ADDRESS { get; set; }
        public string MONTH { get; set; }
        public string SERVICE { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? VOLUME { get; set; }
        public string UNITS { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? TARIFF { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? ONBEGIN { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? CONSTANT { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? LGOTA { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? RECALC { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? OVERALL { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PAYMENTS { get; set; }
        public string PAYDATE { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? SALDO { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? ONEND { get; set; }
        [Key]
        public long id { get; set; }
        public string LOAD_GUID { get; set; }
        public DateTime? LOAD_DATE { get; set; }
        public string PAYED { get; set; }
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
        public int TypeId { get; set; }
        public int DirectionId { get; set; }
        public string icon { get; set; }
        public string ServiceIcon { get; set; }
        public bool PaymentComplete { get; set; }
    }

    public class sp_QUICK_API_Get_accural_payments_param
    {
            public string id { get; set; } 
            public string login { get; set; } 
            public string month { get; set; } 
            public string type { get; set; }
    }

  

    public class RD_Get_accural_payments : ResultData
    {
       
        public Resultdata_sp_QUICK_API_Get_accural_payments_new[] RECORDS { get; set; }

        public RD_Get_accural_payments(string ErrMsg, string ErrNo, string Result, Resultdata_sp_QUICK_API_Get_accural_payments_new[] _records) : base(ErrMsg, ErrNo, Result)
        {
            RECORDS = _records;
        }

    }

    //public class Resultdata_sp_QUICK_API_Get_accural_payments
    //{
        
    //    public string ID { get; set; }        
    //    public string LS { get; set; }       
    //    public string ADDRESS { get; set; }       
    //    public string MONTH { get; set; }        
    //    public string SERVICE { get; set; }        
    //    public string VOLUME { get; set; }       
    //    public string UNITS { get; set; }        
    //    public string TARIFF { get; set; }       
    //    public string ONBEGIN { get; set; }        
    //    public string CONSTANT { get; set; }       
    //    public string LGOTA { get; set; }       
    //    public string RECALC { get; set; }       
    //    public string OVERALL { get; set; }       
    //    public string PAYMENTS { get; set; }        
    //    public string PAYDATE { get; set; }       
    //    public string SALDO { get; set; }       
    //    public string ONEND { get; set; }        
    //    public string LOAD_GUID { get; set; }        
    //    public string PERCENT { get; set; }        
    //    public string MASTER_SERVICE { get; set; }        
    //    public string PAYED { get; set; }        
    //    public string PAY_GUID { get; set; }       
    //    public string SYS_NALOG { get; set; }        
    //    public string STAV_NALOG { get; set; }        
    //    public string APPLE_PAY_SHOPID { get; set; }        
    //    public string APPLE_PAY_INFO { get; set; }        
    //    public string SHOP_ID { get; set; }        
    //    public string INFO_TEXT { get; set; }       
    //    public string AFERT_TEXT { get; set; }
    //}

    public class Resultdata_sp_QUICK_API_Get_accural_payments_new
    {
        public string LS { get; set; }
        public string ADDRESS { get; set; }
        public TotalMonth[] TotalMonth { get; set; }
        
    }

    public class TotalMonth
    {
        public long id { get; set; }
        public string icon { get; set; }
        public string MONTH { get; set; }
        public string SERVICE { get; set; }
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
        public string PAY_GUID { get; set; }
        public string SYS_NALOG { get; set; }
        public string STAV_NALOG { get; set; }
        public string APPLE_PAY_SHOPID { get; set; }
        public string APPLE_PAY_INFO { get; set; }
        public string SHOP_ID { get; set; }
        public string INFO_TEXT { get; set; }
        public string AFERT_TEXT { get; set; }
        public bool PaymentComplete { get; set; }
        public TotalUsl[] TotalUsl { get; set; }
    }
    public class TotalUsl
    {
       
        public string SERVICE { get; set; }
        public string VOLUME { get; set; }
        public string UNITS { get; set; }
        public string TARIFF { get; set; }
        public string LGOTA { get; set; }
        public string RECALC { get; set; }
        public string OVERALL { get; set; }
        public string ONEND { get; set; }
        public string SERVICEICON { get; set; }

    }

   

   
}