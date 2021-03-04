namespace MATORIN_Core_API.Models.V2
{
    public class usp_QUICK_API_new_fcm_token
    {
      public int IDCOUNT { get; set; }
    }
    public class Params_new_fcm_token
    {
            public string  login {get; set;} 
            public string  obj {get; set;} 
            public string  tokenID {get; set;} 
            public string  fcm_token {get; set;} 
            public string  deviceID {get; set;} 
            public string  os {get; set;}
    }

    public class Rootobject_new_fcm_token
    {
        public Resultdata_new_fcm_token ResultData { get; set; }
    }

    public class Resultdata_new_fcm_token
    {
        public string Result { get; set; }
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
     
    }
}