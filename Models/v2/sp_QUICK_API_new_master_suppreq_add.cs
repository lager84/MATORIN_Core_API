namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_new_master_suppreq_add
    {
        public string ID { get; set;}
    }

    public class sp_QUICK_API_new_master_suppreq_add_param
    {
            public string TOKENID { get; set; } 
            public string LOGIN { get; set; } 
            public string GUID { get; set; } 
            public string STATUS { get; set; } 
            public string AUTHOR { get; set; } 
            public string OBJECT { get; set; } 
            public string ROOM { get; set; } 
            public string CLIENT { get; set; } 
            public string SPECIALIST_ID { get; set; } 
            public string RESPONSIBLE_ID { get; set; } 
            public string PHONE_NUMBER { get; set; } 
            public string COMMENT { get; set; } 
            public string FILES { get; set; } 
            public string PAYMENT_SUMM { get; set; } 
            public string PAYED { get; set; } 
            public string SUPPLIER { get; set; } 
            public string COMMENTS { get; set; } 
            public string CUSTOM { get; set; } 
            public string WORKDATE { get; set; } 
            public string WORKBEGIN { get; set; } 
            public string WORKEND { get; set; } 
            public string SUPPLIER_GUID { get; set; } 
            public string OBJECT_ID { get; set; } 
            public string Entrance_Tex { get; set; } 
            public string Floor_Tex { get; set; } 
            public string request_type { get; set; }
    }

    public class Rootobject_new_master_suppreq_add_param
    {
        public ResultData_new_master_suppreq_add_param suppRequest { get; set; }
    }

    public class ResultData_new_master_suppreq_add
    {
        public Resultdata_get_accounts_by_device[] ACCOUNTS { get; set; }
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
    }

    public class Resultdata_get_accounts_by_device
    {

        public string ID { get; set; }
        public string LOGIN { get; set; }
        public string TOKEN_ID { get; set; }
        public string DEVICE_ID { get; set; }
        public string CITY { get; set; }
        public string ADDRESS { get; set; }

    }
}