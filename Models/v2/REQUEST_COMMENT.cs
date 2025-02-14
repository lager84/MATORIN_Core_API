using System;
using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class REQUEST_COMMENT_Prof
    {
        [Key]
       public int COMENT_ID { get; set; }

        public string REQUEST_COMMENT { get; set; }

        public Nullable<System.DateTime> COMMENT_DATETIME { get; set; }
        public int REQUEST_ID { get; set; }
        public string COMMENT_FILE { get; set; }
        public string AUTHOR { get; set; }
        public string H_COMMNET_FILE { get; set; }
        public string REQ_GUID { get; set; }
        public bool? is_vipol { get; set; }
    }
}