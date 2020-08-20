using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_new_slave_suppreq_add_NEW
    {
        [Key]
        public Int64 ID { get; set; }
    }
        public class Params_New_slave_suppreq
        {
            
            public string COMMENT { get; set; }
            public string COMMENTS { get; set; }
            public string CUSTOM { get; set; }
            public string FILES { get; set; }
            public string SERVICE_COMMENT { get; set; }
            public string SERVICE_COST { get; set; }
            public string SERVICE_COUNT { get; set; }
            public string SERVICE_CUSTOM { get; set; }
            public string SERVICE_END_COST { get; set; }
            public string SERVICE_GUID { get; set; }
            public string SERVICE_NAME { get; set; }           
            public string SERVICE_PERCENT { get; set; }
            public string SERVICE_SHOP_ID { get; set; }
            public string WORKBEGIN { get; set; }
            public string WORKDATE { get; set; }
            public string WORKEND { get; set; }
            public string MASTER_GUID { get; set; }
            public string MASTER_ID { get; set; }    
            
        }
     }

