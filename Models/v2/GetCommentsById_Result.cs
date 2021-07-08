namespace MATORIN_Core_API.Models.V2
{
    public class GetCommentsById_Result
    {
        public string COMMENT_FILE { get; set; }
        public string REQUEST_COMMENT { get; set; }
        public System.DateTime? COMMENT_DATETIME { get; set; }
        public string H_COMMNET_FILE { get; set; }
        public string AUTHOR { get; set; }
    }

    public class GetCommentsById_param
    {
        public string rid { get; set; }

        public string req_guid { get; set; }
    }


    public class Rootobject_GetCommentsById
    {
        public ResultData_GetCommentsById ResultData { get; set; }
    }

    public class ResultData_GetCommentsById
    {
        public string ErrMsg { get; set; }
        public string ErrNo { get; set; }
        public Resultdata_GetCommentsById [] Comments { get; set; }
        public string Result { get; set; }
       
    }

    public class Resultdata_GetCommentsById
    {
        public string COMMENT_FILE { get; set; }
        public string REQUEST_COMMENT { get; set; }
        public string COMMENT_DATETIME { get; set; }
        public string H_COMMNET_FILE { get; set; }
        public string AUTHOR { get; set; }
    }
}