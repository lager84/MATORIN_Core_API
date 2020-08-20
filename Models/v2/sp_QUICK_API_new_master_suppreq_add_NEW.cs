using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_new_master_suppreq_add_NEW
    {

        [Key]
        public Int64 ID { get; set; }
    }

    public class Params_Rootobject_New_suppreq
    {
        public Params_New_suppreq suppRequest { get; set; }
    }


    public class Params_New_suppreq
        {
            [Required]
            public string AUTHOR { get; set; }
            [Required]
            public string CLIENT { get; set; }
            [Required]
            public string OBJECT { get; set; }
            [Required]
            public string PAYMENT_SUMM { get; set; }
            [Required]
            public string PHONE_NUMBER { get; set; }
            public string ROOM { get; set; }
            public string STATUS { get; set; }
            [Required]
            public string SUPPLIER { get; set; }
            [Required]
            public string SUPPLIER_GUID { get; set; }
            public Params_New_slave_suppreq[] SUPPSERVICES { get; set; }
            [Required]
            public string login { get; set; }
            public string tokenID { get; set; }
            public string GUID { get; set; }
            public string PAYED { get; set; } = null!;
            public string OBJECT_ID { get; set; } = null!;

    }

        public class Rootobject_New_suppreq
        {
            public Resultdata_New_suppreq ResultData { get; set; }
        }

        public class Resultdata_New_suppreq
        {
            
            public string ErrMsg { get; set; }
            public string ErrNo { get; set; }
            public string Result { get; set; }
            public string ID { get; set; }
            public string COUNT { get; set; }

        }
        

    }

