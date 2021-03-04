using System.ComponentModel.DataAnnotations;

namespace MATORIN_Core_API.Models.V2
{
    public class sp_QUICK_API_show_news_Result
    {
        public string NAME { get; set; }
        public string DETAIL_TEXT { get; set; }
        public string DETAIL_TEXT_TYPE { get; set; }
        public string SEARCHABLE_CONTENT { get; set; }
        public string DETAIL_PICTURE { get; set; }
        public string SUBDIR { get; set; }
        public string IMAGE { get; set; }
        public string FILES { get; set; }
        public bool? IS_IMPORTANT { get; set; }
        public bool? TOP_ATTACHED { get; set; }
        public string FILE_NAME { get; set; }
        public string AUTHOR { get; set; }
        public int? DATE_CREATE { get; set; }
    }

    public class sp_QUICK_API_show_news__params
    {
        [Required]
        public string ID { get; set; }
    }

    public class Rootobject_show_news
    {
        public ResultData_show_news ResultData { get; set; }

    }

    
    public class ResultData_show_news
    {
        public string Result { get; set; }
        public string ErrNo { get; set; }
        public string ErrMsg { get; set; }
        public string DETAIL_PICTURE { get; set; }
        public string DETAIL_TEXT { get; set; }
        public string DETAIL_TEXT_TYPE { get; set; }
        public string SEARCHABLE_CONTENT { get; set; }
        public string CUSTOM { get; set; }
        public string NAME { get; set; }
        public string SUBDIR { get; set; }
        public string IMAGE { get; set; }
        public string FILES { get; set; }
        public string IS_IMPORTANT { get; set; }
        public string TOP_ATTACHED { get; set; }
        public string FILE_NAME { get; set; }
        public string AUTHOR { get; set; }
        public string DATE_CREATE { get; set; }


    }

    
    

}