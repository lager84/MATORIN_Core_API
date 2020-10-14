using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_new_slave_suppreq_edit_Result
    {
        [Key]
        public Int64 ID { get; set; }
    }

    public class Params_Rootobject_Edit_slave_suppreq
    {
        public Params__Edit_slave_suppreq[] supp_slave_edit_Request { get; set; }
    }

    public class Params__Edit_slave_suppreq
    {
            public string ID { get; set; }
            public string GUID { get; set; }
            public string  SERVICE_GUID {get; set;} 
            public string  SERVICE_NAME {get; set;} 
            public string  SERVICE_COST {get; set;} 
            public string  SERVICE_COUNT {get; set;} 
            public string  SERVICE_END_COST {get; set;} 
            public string  SERVICE_PERCENT {get; set;} 
            public string  SERVICE_SHOP_ID {get; set;} 
            public string  SERVICE_COMMENT {get; set;} 
            public string  SERVICE_CUSTOM {get; set;} 
            public string  MASTER_GUID {get; set;} 
            public string  MASTER_ID {get; set;}
    }

    public class Rootobject_Edit_slave_suppreq
    {
        public Resultdata_Edit_slave_suppreq ResultData { get; set; }
    }

    public class Resultdata_Edit_slave_suppreq
    {

        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public string Result { get; set; }
        public string ID { get; set; }
        public string COUNT { get; set; }

    }
}