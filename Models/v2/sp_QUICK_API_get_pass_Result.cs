using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_get_pass_Result
    {
        
        public long ID { get; set; }
        public string TOKENID { get; set; }
        public string LOGIN { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string PHONE_NUMBER { get; set; }
        public string COMMENT { get; set; }
        public string FILES { get; set; }
        public System.DateTime CRDATE { get; set; }
        public string PASS_FOR { get; set; }
        public string PASS_TYPE { get; set; }
        public System.DateTime? DATE_FROM { get; set; }
        public System.DateTime? DATE_TO { get; set; }
        public int? PERSON_CAR { get; set; }
        public string NAME { get; set; }
        public string CAR_MODEL { get; set; }
        public string CAR_NUMBER { get; set; }
        public string PARKING_TYPE { get; set; }
        public string CAR_PARKING_NUMBER { get; set; }
        public string CAR_TYPE { get; set; }
        public string PHONE { get; set; }
        
        [Key]
        public long? slaveID { get; set; }
    }

    public class sp_QUICK_API_get_pass_param
    {
        public string tokenID{get; set;} 
        public string login{get; set;} 
        public string ID{get; set;}
    }

    public class Rootobject_sp_QUICK_API_get_pass
    {
        public ResultData_sp_QUICK_API_get_pass ResultData { get; set; }

    }

    public class ResultData_sp_QUICK_API_get_pass
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }    
        public string ID {get; set;}
        public string tokenID { get; set;}
        public string login { get; set; }
        public string STATUS { get; set; }
        public string AUTHOR { get; set; }
        public string OBJECT { get; set; }
        public string ROOM { get; set; }
        public string CLIENT { get; set; }
        public string phone { get; set; }
        public string comment { get; set; }
        public string FILES { get; set; }
        public string CRDATE { get; set; }
        public string PASS_FOR { get; set; }
        public string PASS_TYPE { get; set; }
        public string DATE_FROM { get; set; }
        public string DATE_TO { get; set; }
        public One_pass[] PASSES { get; set; }
       
    }

    public class One_pass
    {
       
        public string tokenID { get; set; }
        
        public string login { get; set; }
       
        public string PERSON_CAR { get; set; }
      
        public string NAME { get; set; }
  
        public string CAR_MODEL { get; set; }
   
        public string CAR_NUMBER { get; set; }
       
        public string PARKING_TYPE { get; set; }
        
        public string CAR_PARKING_NUMBER { get; set; }
      
        public string CAR_TYPE { get; set; }
        
        public string phone { get; set; }
    }

}