using System;

namespace MATORIN_Core_API.Models.V2
{
    public class GetCommentsById
    {

        public string COMMENT_FILE { get; set; }

        public string REQUEST_COMMENT { get; set; }

        public Nullable<System.DateTime> COMMENT_DATETIME { get; set; }

        public string H_COMMNET_FILE { get; set; }

        public string AUTHOR { get; set; }
    }
}