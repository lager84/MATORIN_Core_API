using MATORIN_Core_API.Models.v2;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_Get_bank_payments
    {
        [Key]
        public long id { get; set; }
        public DateTime? PAY_DATE { get; set; }
        public string PAY_TIME { get; set; }
        public string SOURCE { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? PAY_SUMM { get; set; }
        public string FIO { get; set; }
        public string CUSTOM { get; set; }
        public DateTime? DATESTAMP { get; set; }
    }

    public class sp_QUICK_API_Get_bank_payments_param
    {       
        public string login { get; set; }       
    }


    public class RD_Get_bank_payments : ResultData
    {
        public Resultdata_sp_QUICK_API_Get_bank_payments[] RECORDS { get; set; }



        public RD_Get_bank_payments(string ErrMsg, string ErrNo, string Result, Resultdata_sp_QUICK_API_Get_bank_payments[] _records) : base(ErrMsg, ErrNo, Result)
        {
            RECORDS = _records;
        }

    } 



    public class Resultdata_sp_QUICK_API_Get_bank_payments
    {
        
        public string ID { get; set; }        
        public string PAY_DATE { get; set; }        
        public string PAY_TIME { get; set; }        
        public string SOURCE { get; set; }        
        public string PAY_SUMM { get; set; }       
        public string FIO { get; set; }        
        public string CUSTOM { get; set; }
    }
}