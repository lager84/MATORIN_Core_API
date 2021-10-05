using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Models
{
    public class sp_QUICK_API_get_prof_services_by_request_Result
    {
        [Key]
        public Nullable<int> REQUEST_ID { get; set; }
        public Nullable<int> P_SERVICE_ID { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public Nullable<decimal> QUANTITY { get; set; }
        public string COST { get; set; }
        public string SERVICE_SUPPLIER { get; set; }
        public string SERVICE_NAME { get; set; }
        public string SERVICE_UNIT { get; set; }
        public string SERVICE_NOTES { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public Nullable<decimal> SERVICE_COST { get; set; }
        public string SERVICE_ICON { get; set; }
        public string SERVICE_PROJECT { get; set; }
        public string SERVICE_GROUP { get; set; }
        public string SUPPLIER_GUID { get; set; }
        public string SERVICE_GUID { get; set; }

    }
}
