using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_meter_list_ub
    {
        public string USER_ID { get; set; }
        [Key]
        public int ID { get; set; }
        public string METER_NUMBER { get; set; }
        public  long? PREVIOUS_DATE_CONTROL { get; set; }
        public  long? NEXT_DATE_CONTROL { get; set; }
        public string TYPE { get; set; }
        public int TARIFFS { get; set; }
        public  long? DATE { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public  decimal? VALUE { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public  decimal? VALUE2 { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public  decimal? VALUE3 { get; set; }
        public string IS_AUTO { get; set; }
        public  int? START_CNTR { get; set; }
        public  int? STOP_CNTR { get; set; }
    }

    public class sp_QUICK_API_get_meter_param
    {
        [Required]
        public string tokenID { get; set; }
    }

    public class Rootobject_sp_QUICK_API_get_meter
    {
        public ResultData_sp_QUICK_API_get_meter ResultData { get; set; }
    }

    public class ResultData_sp_QUICK_API_get_meter
    {

        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }      
        public Resultdata_sp_QUICK_API_get_meter [] METERS { get; set; }
        public string Result { get; set; }
        public string START_CNTR { get; set; }
        public string STOP_CNTR { get; set; }

    }

public class Resultdata_sp_QUICK_API_get_meter
    {
        
        public string USER_ID { get; set; }       
        public string ID { get; set; }
        public string TYPE { get; set; }       
        public string METER_NUMBER { get; set; }       
        public string TARIFFS { get; set; }       
        public string PREVIOUS_DATE_CONTROL { get; set; }       
        public string NEXT_DATE_CONTROL { get; set; }       
        public string DATE { get; set; }       
        public string VALUE { get; set; }      
        public string VALUE2 { get; set; }       
        public string VALUE3 { get; set; }       
        public string IS_AUTO { get; set; }
    }
}