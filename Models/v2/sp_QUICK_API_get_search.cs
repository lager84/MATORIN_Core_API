using MATORIN_Core_API.Models.v2;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_search
    {
        [Key]
        public long id { get; set; }
        public long parent_id { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_NOTES { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? SERVICE_COST { get; set; }
        public bool IS_DELETED { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public string DIRECTION_GUID { get; set; }
        public bool SupplierServicesForClient { get; set; }
        public DateTime DataTimeStamp { get; set; }
        public string RESP_GROUP_ID { get; set; }
        public int ProjectId { get; set; }
        public string SERVICE_SUPPLIER { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string SERVICE_ICON { get; set; }
        public long? SERVICE_SORT_ORDER { get; set; }
        public string SERVICE_PROJECT { get; set; }

    }

    public class sp_QUICK_API_get_search_param
    {
            public string search { get; set; } 
            public string tokenID { get; set; } 
          
    }

  

    public class RD_get_search : ResultData
    {
       
        public Resultdata_sp_QUICK_API_search[] RECORDS { get; set; }

        public RD_get_search(string ErrMsg, string ErrNo, string Result, Resultdata_sp_QUICK_API_search[] _records) : base(ErrMsg, ErrNo, Result)
        {
            RECORDS = _records;
        }

    }

   

    public class Resultdata_sp_QUICK_API_search
    {
        public string id { get; set; }
        public string parent_id { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_NOTES { get; set; }       
        public string SERVICE_COST { get; set; }
        public string IS_DELETED { get; set; }
        public string SERVICE_GUID { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public string DIRECTION_GUID { get; set; }
        public string SupplierServicesForClient { get; set; }
        public string DataTimeStamp { get; set; }
        public string RESP_GROUP_ID { get; set; }
        public string ProjectId { get; set; }
        public string SERVICE_SUPPLIER { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string SERVICE_ICON { get; set; }
        public string SERVICE_SORT_ORDER { get; set; }
        public string SERVICE_PROJECT { get; set; }

    }

   
   

   
}