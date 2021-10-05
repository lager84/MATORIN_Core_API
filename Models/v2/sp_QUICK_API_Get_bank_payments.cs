using MATORIN_Core_API.Models.v2;
using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_Get_bank_payments
    {
        [Key]
        public long id { get; set; }
        public DateTime? PAY_DATE { get; set; }
        public string PAY_TIME { get; set; }
        public string SOURCE { get; set; }
        public decimal? PAY_SUMM { get; set; }
        public string FIO { get; set; }
        public string CUSTOM { get; set; }
        public DateTime? DATESTAMP { get; set; }
    }

    public class sp_QUICK_API_Get_bank_payments_param
    {       
        public string login { get; set; }       
    }

    public class Rootobject_sp_QUICK_API_Get_bank_payments
    {
        public ResultData_Get_bank_payments ResultData { get; set; }
    }

    public class ResultData_Get_bank_payments
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public Resultdata_sp_QUICK_API_Get_bank_payments[] RECORDS { get; set; }
        public string Result { get; set; }
    }



    //public class ResultData_Get_bank_payments : ResultData
    //{

    //    public Resultdata_sp_QUICK_API_Get_bank_payments[] RECORDS { get; set; }


    //    public ResultData_Get_bank_payments(string _ErrMsg, string _ErrNo, string _Result, Resultdata_sp_QUICK_API_Get_bank_payments[] _records) : base(_ErrMsg, _ErrNo, _Result)
    //    {
    //        RECORDS = _records;
    //    }


    //}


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