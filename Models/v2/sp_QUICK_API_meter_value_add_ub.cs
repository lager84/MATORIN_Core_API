using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_meter_value_add_ub
    {
       
        public string ErrMsg { get; set; }
        public DateTime? NEXT_DATE { get; set; }
        public string START { get; set; }
        public string STOP { get; set; }
    }

    public class sp_QUICK_API_meter_value_add_ub_param
    {
            public string ID { get; set; } 
            public string VALUE { get; set; } 
            public string VALUE2 { get; set; } 
            public string VALUE3 { get; set; }
    }

    public class Rootobject_sp_QUICK_API_meter_value_add_ub
    {
        public ResultData_meter_value_add_ub ResultData { get; set; }
    }

    public class ResultData_meter_value_add_ub
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }
}